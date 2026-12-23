using System.Collections;
using System.Collections.Generic;
using System.Linq;
using OpenAI;
using OpenAI.Chat;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Word Naming ("Name" task). Flows like Find Object: a random character is framed in the same
/// Focus Scene close-up and starts talking (a short story with clues about a word, paged with the
/// ◀ ▶ arrows, the object not shown yet). On the last line a "Show me" button reveals the object in
/// the HUD and opens the answer step, which has three versions that rotate each round:
///   1. choice boxes, audio only      2. choice boxes, audio + text      3. letter tiles (spell it)
/// Reuses the scene's <see cref="FindObjectTask"/> for framing/HUD/NPC services; created
/// automatically by <see cref="WordNamingBootstrap"/> when the pending task is
/// <see cref="TaskType.Name"/>, so no scene setup is needed.
/// </summary>
public class WordNamingTask : MonoBehaviour
{
    private const int CARD_SLOT_INDEX = 1;
    private const int OPTION_COUNT    = 4;

    private FindObjectTask   _host;
    private ARDialogueMode   _arMode;
    private CharacterAgent   _agent;
    private CharacterProfile _profile;
    private SpeechBubbleUI   _bubble;
    private WordChoiceUI     _choices;
    private DialogueNavigationUI _navUI;
    private Voice            _voice = Voice.Alloy;
    private float            _pitch = 1f;
    private GameObject       _lumiereButton;

    private List<WordNamingItem> _pool;
    private WordNamingItem       _target;
    private WordNamingItem       _lastTarget;
    private List<WordNamingItem> _options = new List<WordNamingItem>();
    private List<Message>        _conversation;
    private WordNamingGame.Mode  _mode;
    private WordNamingPreparedRound _prepared; // this round's story and speech, if made ahead of time

    private List<DialogueLine> _lines = new List<DialogueLine>();
    private List<string>       _keywords;
    private int                _lineIndex;
    private bool               _answering;

    private int  _roundIndex;
    private bool _active;
    private bool _busy;
    private Coroutine _linesRoutine;

    private bool       _agentWasMoved;
    private Vector3    _agentOriginalPos;
    private Quaternion _agentOriginalRot;

    private string SpeakerName => !string.IsNullOrEmpty(_profile?.displayName) ? _profile.displayName : "Lumiere";

    private void Start()
    {
        if (SceneTransitionManager.Instance != null &&
            SceneTransitionManager.Instance.PeekPendingTask(out TaskType t) &&
            t == TaskType.Name &&
            SceneTransitionManager.Instance.ConsumePendingTask(out _))
        {
            Begin();
        }
    }

    public void Begin()
    {
        if (_active) return;
        Debug.Log("[WordNamingTask] Begin()");

        _host = FindFirstObjectByType<FindObjectTask>();
        if (_host == null)
        {
            Debug.LogError("[WordNamingTask] No FindObjectTask in this scene — it provides the shared " +
                           "framing/HUD services. Cannot start.");
            return;
        }

        _pool = WordNamingGame.CollectItems();
        if (_pool.Count < 2)
        {
            Debug.LogWarning("[WordNamingTask] Need at least 2 named Interactive objects in the scene.");
            return;
        }

        _agent = PickAgent(WordNamingSessionPool.ReadyProfiles(WordNamingGame.Mode.ChoiceAudio));
        if (_agent == null)
        {
            Debug.LogWarning("[WordNamingTask] No CharacterAgent found in the scene.");
            return;
        }

        _active     = true;
        _profile    = _host.CharacterRegistry != null ? _host.CharacterRegistry.GetProfile(_agent.characterID) : null;
        VoiceCast.Initialize(_host.CharacterRegistry);
        _voice      = CharacterVoiceMap.GetVoice(_profile);
        _pitch      = CharacterVoiceMap.GetPitch(_profile);
        _roundIndex = 0;
        FillerVoiceCache.Prepare(_host.FillerPhraseBank, _voice);

        _lumiereButton = GameObject.Find("Lumiere_Button");
        if (_lumiereButton != null) _lumiereButton.SetActive(false);

        _agent.HideIcon();
        _host.HideOtherNPCs(_agent);
        FindObjectTask.PauseNPC(_agent);

        Transform staging = _host.NpcStagingPoint;
        _agentWasMoved = staging != null;
        if (_agentWasMoved)
        {
            _agentOriginalPos = _agent.transform.position;
            _agentOriginalRot = _agent.transform.rotation;
            _agent.transform.SetPositionAndRotation(staging.position, staging.rotation);
        }

        _host.ComputeFraming(_agent, out Vector3 camPos, out Quaternion camRot);
        Vector3 towardCam = camPos - _agent.transform.position;
        towardCam.y = 0f;
        if (towardCam.sqrMagnitude > 0.001f)
            _agent.transform.rotation = Quaternion.LookRotation(towardCam, Vector3.up);

        _arMode = ARDialogueMode.Instance != null ? ARDialogueMode.Instance : _host.GetComponent<ARDialogueMode>();
        if (_arMode != null) _arMode.EnterDialogueMode(camPos, camRot, OnFocusEntered);
        else OnFocusEntered();
    }

    private void OnFocusEntered()
    {
        SpawnBubble();
        FindObjectTask.SetTalking(_agent, true);
        _host.ExternalTaskOwnsHud = true;
        EnsureNavUI();
        StartRound();
    }

    // ── Rounds ─────────────────────────────────────────────────────────────────

    private void StartRound()
    {
        _busy      = true;
        _answering = false;
        _choices.Hide();
        _navUI.Hide();
        HideHud();

        // Rotate the answer version each round; letters needs a word short enough to spell.
        _mode = (WordNamingGame.Mode)(_roundIndex % 3);

        // A round prepared ahead of time (story and speech already made) starts without any wait.
        _prepared = WordNamingSessionPool.TryTake(_profile?.characterID, _mode, _pool, _lastTarget?.Key);
        if (_prepared != null)
        {
            _mode       = _prepared.Mode;
            _target     = _prepared.Target;
            _options    = _prepared.Options;
            _lastTarget = _target;
            _ = RunStoryAsync();
            return;
        }

        var candidates = _pool.Where(p => p != _lastTarget).ToList();
        if (_mode == WordNamingGame.Mode.Letters)
        {
            var spellable = candidates.Where(WordNamingGame.CanSpell).ToList();
            if (spellable.Count > 0) candidates = spellable;
            else _mode = WordNamingGame.Mode.ChoiceAudio;
        }
        _target     = candidates[Random.Range(0, candidates.Count)];
        _lastTarget = _target;

        _options = WordNamingGame.PickDistractors(_target, _pool, OPTION_COUNT - 1);
        _options.Add(_target);
        _options = _options.OrderBy(_ => Random.value).ToList();

        _ = RunStoryAsync();
    }

    private async System.Threading.Tasks.Task RunStoryAsync()
    {
        WordNamingGame.Reply reply;
        if (_prepared != null)
        {
            _conversation = _prepared.Conversation;
            reply = new WordNamingGame.Reply { Lines = _prepared.Lines, Keywords = _prepared.Keywords };
            foreach (KeyValuePair<string, AudioClip> clip in _prepared.Clips)
                TTSManager.Manager?.Preload(clip.Key, _voice, clip.Value);
            _prepared = null;
        }
        else
        {
            List<WordNamingItem> distractors = _options.Where(o => o != _target).ToList();
            _conversation = WordNamingGame.BuildInitialMessages(_target, distractors, _profile, _mode);
            reply = await WordNamingGame.SendAsync(_conversation, WordNamingGame.FallbackLines(_target, _mode));
            if (!_active) return;
        }

        _keywords  = reply.Keywords;
        _lines     = reply.Lines.Select(l => new DialogueLine { speakerName = SpeakerName, text = l }).ToList();
        _lineIndex = 0;

        // Prepare every other line of this round now, so Next never waits for speech: the rest of the
        // intro, the success line, then the answer names (spoken when tapped). The first line is spoken live.
        var ahead = new List<string>(reply.Lines.Skip(1));
        ahead.Add(WordNamingGame.SuccessLine(_target));
        ahead.AddRange(_options.Select(o => o.Name));
        TTSManager.Manager?.Prefetch(ahead, _voice);

        // Start preparing the next round for this character while this one is played.
        WordNamingSessionPool.RequestAhead(_profile, (WordNamingGame.Mode)((_roundIndex + 1) % 3), _pool, _target.Key);

        _navUI.OnPrevious   = OnPrev;
        _navUI.OnNext       = OnNext;
        _navUI.OnLookAround = EnterAnswerPhase;
        _navUI.SetLookAroundLabel("Show me");
        _navUI.HideHintButton();
        _navUI.Show(_lineIndex, _lines.Count);
        _bubble.Show(_lines[_lineIndex]);
        _busy = false;
    }

    private void OnPrev()
    {
        if (_lineIndex <= 0) return;
        _lineIndex--;
        _bubble.Show(_lines[_lineIndex]);
        _navUI.RefreshButtons(_lineIndex, _lines.Count);
    }

    private void OnNext()
    {
        if (_lineIndex >= _lines.Count - 1)
        {
            if (!_answering) _navUI.ShowLookAround();
            return;
        }
        _lineIndex++;
        _bubble.Show(_lines[_lineIndex]);
        _navUI.RefreshButtons(_lineIndex, _lines.Count);
    }

    /// <summary>"Show me" tapped: reveals the object in the HUD and opens this round's answer step.</summary>
    private void EnterAnswerPhase()
    {
        if (!_active || _answering) return;
        _answering = true;

        GameObject hud = _host.HudSelectedObjects;
        if (hud != null) hud.SetActive(true);
        StartCoroutine(ShowTargetInHud());

        _navUI.Show(_lineIndex, _lines.Count); // arrows stay, so the story can be re-read while answering
        _bubble.ShowKeywords(_keywords);

        switch (_mode)
        {
            case WordNamingGame.Mode.Letters:
                _choices.PresentLetters(_target.Name);
                break;
            default:
                _choices.Present(_options.Select(o => o.Name).ToList(), _mode == WordNamingGame.Mode.ChoiceText);
                break;
        }
        _choices.SetInteractable(true);
    }

    private IEnumerator ShowTargetInHud()
    {
        if (CommandsCenter.Manager == null || CommandsCenter.Manager.Card == null) yield break;
        yield return StartCoroutine(CommandsCenter.Manager.put_single_object_in_card(_target.Key, CARD_SLOT_INDEX));
    }

    // ── Answers ────────────────────────────────────────────────────────────────

    private void OnOptionTapped(int index)
    {
        if (!_active || index < 0 || index >= _options.Count) return;
        TTSManager.Manager?.Speak(_options[index].Name, _voice, _pitch);
    }

    private void OnSubmit(int index)
    {
        if (!_active || _busy || index < 0 || index >= _options.Count) return;
        WordNamingItem picked = _options[index];
        if (picked == _target)
        {
            _choices.MarkCorrect(index);
            HandleCorrect();
        }
        else
        {
            _choices.MarkWrong(index);
            HandleWrong(picked.Name);
        }
    }

    private void OnLettersSubmit(string attempt)
    {
        if (!_active || _busy) return;
        if (string.Equals(attempt, WordNamingGame.LettersOf(_target.Name), System.StringComparison.OrdinalIgnoreCase))
        {
            _choices.MarkLettersCorrect();
            HandleCorrect();
        }
        else
        {
            _choices.ResetLetters();
            HandleWrong(attempt);
        }
    }

    private void HandleCorrect()
    {
        _busy = true;
        _choices.SetInteractable(false);
        PlayLines(new List<string> { WordNamingGame.SuccessLine(_target) },
                  () =>
                  {
                      _navUI.Hide();
                      _choices.ShowEndChoice();
                      _choices.SetInteractable(true);
                      _busy = false;
                  });
    }

    private void HandleWrong(string wrongAnswer)
    {
        _busy = true;
        _choices.SetInteractable(false);
        _ = RunWrongAsync(wrongAnswer);
    }

    private async System.Threading.Tasks.Task RunWrongAsync(string wrongAnswer)
    {
        _conversation.Add(WordNamingGame.BuildWrongMessage(_target, wrongAnswer));

        // Cover the wait for the AI's reply with a short filler in this character's voice.
        FillerPhraseBankSO fillers = _host != null ? _host.FillerPhraseBank : null;
        if (fillers != null) _bubble?.ShowHelperStitchedFiller(fillers.wrongGuessPhrases.PickRandomPhrases());

        WordNamingGame.Reply reply = await WordNamingGame.SendAsync(
            _conversation,
            new List<string> { "That's not quite it. Listen again and try once more." });
        if (!_active) return;
        while (_bubble != null && _bubble.IsFillerPlaying) await System.Threading.Tasks.Task.Yield(); // let the filler finish
        _bubble?.HideHelper();
        PlayLines(reply.Lines, () => { _choices.SetInteractable(true); _busy = false; });
    }

    private void OnNextRound()
    {
        if (!_active || _busy) return;
        _roundIndex++;
        StartRound();
    }

    // ── Dialogue playback ──────────────────────────────────────────────────────

    private void PlayLines(List<string> lines, System.Action onComplete)
    {
        TTSManager.Manager?.Prefetch(lines.Skip(1), _voice); // the first line is spoken live
        if (_linesRoutine != null) StopCoroutine(_linesRoutine);
        _linesRoutine = StartCoroutine(PlayLinesRoutine(lines, onComplete));
    }

    private IEnumerator PlayLinesRoutine(List<string> lines, System.Action onComplete)
    {
        foreach (string line in lines)
        {
            if (_bubble == null) break;
            _bubble.Show(new DialogueLine { speakerName = SpeakerName, text = line });
            yield return null;
            yield return new WaitUntil(() => TTSManager.Manager == null || !TTSManager.Manager.IsPlaying);
            yield return new WaitForSeconds(0.4f);
        }
        _linesRoutine = null;
        onComplete?.Invoke();
    }

    // ── Bubble / nav / HUD ─────────────────────────────────────────────────────

    private void SpawnBubble()
    {
        Transform stack = _host.GetDialogueStackParent();
        var go = new GameObject("SpeechBubble_WordNaming", typeof(RectTransform));
        if (stack != null) go.transform.SetParent(stack, false);

        _bubble = go.AddComponent<SpeechBubbleUI>();
        _bubble.SetVoice(_voice, _pitch);
        _bubble.OnExitClicked = Finish;

        Transform panel = _bubble.transform.Find("BubblePanel");
        _choices = WordChoiceUI.Create(_bubble.transform, panel as RectTransform);
        _choices.OnOptionTapped = OnOptionTapped;
        _choices.OnSubmit       = OnSubmit;
        _choices.OnLettersSubmit = OnLettersSubmit;
        _choices.OnNextRound    = OnNextRound;
        _choices.OnDone         = Finish;
    }

    private void EnsureNavUI()
    {
        if (_navUI != null) return;
        _navUI = new GameObject("WordNamingNavUI").AddComponent<DialogueNavigationUI>();
    }

    private void HideHud()
    {
        CommandsCenter.Manager?.Card?.ForceHideImmediate(CARD_SLOT_INDEX);
        GameObject hud = _host != null ? _host.HudSelectedObjects : null;
        if (hud != null) hud.SetActive(false);
        _bubble?.ShowKeywords(null);
    }

    private void LateUpdate()
    {
        if (_bubble == null || !_active || _host == null) return;
        Transform stack = _host.GetDialogueStackParent();
        if (stack == null) return;

        RectTransform bubbleRT = _bubble.GetComponent<RectTransform>();
        bubbleRT.anchorMin = new Vector2(0.5f, 1f);
        bubbleRT.anchorMax = new Vector2(0.5f, 1f);
        bubbleRT.pivot     = new Vector2(0.5f, 1f);

        float yOffset = 0f;
        GameObject hud = _host.HudSelectedObjects;
        if (hud != null && hud.activeInHierarchy)
        {
            RectTransform hudRT = hud.GetComponent<RectTransform>();
            yOffset = -((hudRT != null ? hudRT.rect.height : 0f) + 20f);
        }
        bubbleRT.anchoredPosition = new Vector2(0f, yOffset);
    }

    // ── Finish ─────────────────────────────────────────────────────────────────

    private void Finish()
    {
        if (!_active) return;
        _active = false;

        if (_linesRoutine != null) { StopCoroutine(_linesRoutine); _linesRoutine = null; }
        HideHud();
        if (_navUI != null) _navUI.Hide();
        if (_host != null) _host.ExternalTaskOwnsHud = false;
        if (_lumiereButton != null) _lumiereButton.SetActive(true);

        CharacterAgent finished = _agent;
        bool           moved    = _agentWasMoved;
        Vector3        pos      = _agentOriginalPos;
        Quaternion     rot      = _agentOriginalRot;
        FindObjectTask host     = _host;

        System.Action teardown = () =>
        {
            if (_bubble != null) { _bubble.Hide(); Destroy(_bubble.gameObject); _bubble = null; }
            if (_navUI != null) { Destroy(_navUI.gameObject); _navUI = null; }
            FindObjectTask.SetTalking(finished, false);
            if (finished != null)
            {
                finished.ShowIcon(TaskType.Name);
                if (moved) finished.transform.SetPositionAndRotation(pos, rot);
                FindObjectTask.ResumeNPC(finished);
            }
            if (host != null) host.RestoreHiddenNPCs();
            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.ReturnHome();
        };

        if (_arMode != null && _arMode.IsInDialogueMode) _arMode.ExitDialogueMode(teardown);
        else if (_arMode != null) _arMode.FadeOutThen(teardown);
        else teardown();
    }

    /// <summary>Characters in the scene that may host this game (shared with the preparation pool).</summary>
    public static CharacterAgent[] EligibleAgents()
    {
        CharacterAgent[] all = FindObjectsByType<CharacterAgent>(FindObjectsSortMode.None)
            .Where(a => a != null && a.gameObject.activeInHierarchy).ToArray();
        CharacterAgent[] eligible = all
            .Where(a => a.eligibleTaskTypes == null || a.eligibleTaskTypes.Count == 0 ||
                        a.eligibleTaskTypes.Contains(TaskType.Name))
            .ToArray();
        return eligible.Length > 0 ? eligible : all;
    }

    private static CharacterAgent PickAgent(HashSet<string> preferredIds)
    {
        CharacterAgent[] pool = EligibleAgents();

        // Prefer a character whose first round was already prepared.
        CharacterAgent[] prepared = pool.Where(a => preferredIds != null && preferredIds.Contains(a.characterID)).ToArray();
        if (prepared.Length > 0) pool = prepared;
        return pool.Length == 0 ? null : pool[Random.Range(0, pool.Length)];
    }
}

/// <summary>Creates a <see cref="WordNamingTask"/> in any scene loaded while a Name task is pending.</summary>
public static class WordNamingBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (SceneTransitionManager.Instance == null) return;
        if (!SceneTransitionManager.Instance.PeekPendingTask(out TaskType task) || task != TaskType.Name) return;
        if (Object.FindFirstObjectByType<WordNamingTask>() != null) return;
        Debug.Log($"[WordNamingBootstrap] Scene '{scene.name}' loaded with a pending Name task — creating WordNamingTask.");
        new GameObject("WordNamingTask").AddComponent<WordNamingTask>();
    }
}

// Lumiere design board data. Edit this file to add sketches and mocks; open storyboard.html to view.
//
// To add a picture: put the file in sketches/, mocks/ or references/, then add its path to the card's
// "images" list, e.g. images: ["sketches/b4-orb-states.png"]. Missing files show as an empty slot.
// status: "idea" | "sketch" | "mock" | "approved" | "built"
// step: the phase or step ID in ROADMAP.md, so the card and the plan stay connected.
// surfaces (optional): any of "pc", "tablet", "portrait", "landscape", "headset"; leave out for all.

window.BOARD = {
  updated: "2026-12-17",

  phases: [
    {
      id: "0", name: "Define",
      goal: "Agree goals, skills, content model, architecture and design system before new code.",
      cards: [
        { step: "0B.6", title: "Lumiere orb — 3D prototype", status: "mock",
          notes: "Shader prototype: drifting colours at two depths, soap-bubble rim, glass highlight, the L as a raised tube; colours follow the palette; nine states. Open mocks-v2/orb3d.html.", surfaces: ["pc", "tablet", "portrait", "landscape"], images: ["mocks-v2/png/orb3d-palettes.png"] },
        { step: "0B.2", title: "Core user journeys", status: "idea",
          notes: "First day with Lumiere, naming session, short text, bank role-play, switching views. See Journeys.", images: [] },
        { step: "0B.3", title: "Wireframes for every screen", status: "idea",
          notes: "Screen inventory in EXPERIENCE.md §5, for each surface it appears on.", images: [] },
        { step: "0B.4", title: "Orientation rules", status: "idea",
          notes: "Phone: portrait and landscape designed; PC landscape; headset landscape, world-space panels.", surfaces: ["pc", "portrait", "landscape", "headset"], images: [] },
        { step: "0B.5", title: "Design system v0", status: "idea",
          notes: "Palette, type, spacing; bubble, answer card, mic button, keyboard, reader, chat, orb; accessibility rules.", images: [] },
        { step: "0B.6", title: "Lumiere orb: 8 states", status: "idea",
          notes: "Idle, attention, listening, thinking, speaking, happy, encouraging, offline. Bottom centre; in XR at the table edge.", images: [] }
      ]
    },
    {
      id: "1", name: "Foundation",
      goal: "Every building block real, minimal, tested and wired end to end.",
      cards: [
        { step: "1.21", title: "Settings", status: "sketch",
          notes: "Me, look (theme, colours, contrast), text, voices (Lumiere's voice, speed), when Lumiere offers help, hearing, moving, sessions, XR, my data. Every setting also by asking Lumiere.", images: ["mocks/wf-settings-portrait.png", "mocks/wf-settings-landscape.png", "mocks/wf-settings-tablet-p.png", "mocks/wf-settings-tablet-l.png", "mocks/wf-settings-pc.png", "mocks/wf-settings-headset.png"] },
        { step: "1.14", title: "Answer input: text, voice, tap, picture", status: "sketch",
          notes: "One answer area for all, shown in the naming round. Mic button with level meter. Spelling slips accepted.", images: ["mocks/wf-naming-round-portrait.png", "mocks/wf-naming-round-pc.png"] },
        { step: "1.17", title: "XR keyboard and large-target mode", status: "idea",
          notes: "Large on-screen keyboard, dictation, letter tiles; one-handed reach.", surfaces: ["headset"], images: [] },
        { step: "1.16", title: "View switch: 3D / tabletop", status: "idea",
          notes: "Where the switch lives; how the transition looks.", images: [] },

        { step: "1.18", title: "Lumiere's panel: the core that never changes", status: "sketch",
          notes: "Top: the best help for this moment. Always: say it again, what do I do, talk to me, take a break, go home, quick settings, go back, show me around. Works offline and without the AI.", images: ["mocks/wf-lumiere-panel-portrait.png", "mocks/wf-lumiere-panel-landscape.png", "mocks/wf-lumiere-panel-tablet-p.png", "mocks/wf-lumiere-panel-tablet-l.png", "mocks/wf-lumiere-panel-pc.png", "mocks/wf-lumiere-panel-headset.png"] }
      ]
    },
    {
      id: "2", name: "A day at Home",
      goal: "The core loop in depth: Lumiere, naming and understanding, cues, say it, progress.",
      cards: [
        { step: "2.2", title: "Mock v2: naming round", status: "mock",
          notes: "Scene + tinted veil, tinted glass Question card, Focus frame, Lumiere dock, Say it button. Open mocks-v2/lumiere-v2.html to switch screen, device, palette, effects, font, dock and section names.", surfaces: ["portrait", "landscape", "tablet", "pc"], images: ["mocks-v2/png/v2-naming-portrait.png", "mocks-v2/png/v2-naming-landscape.png", "mocks-v2/png/v2-naming-tablet.png", "mocks-v2/png/v2-naming-pc.png"] },
        { step: "2.2", title: "Mock v2: Lumiere offers help", status: "mock",
          notes: "Glow and Lumiere tip; tried answers fade.", surfaces: ["portrait", "landscape", "tablet", "pc"], images: ["mocks-v2/png/v2-offer-portrait.png", "mocks-v2/png/v2-offer-landscape.png", "mocks-v2/png/v2-offer-tablet.png", "mocks-v2/png/v2-offer-pc.png"] },
        { step: "1.18", title: "Mock v2: tap Lumiere (layer + panel)", status: "mock",
          notes: "The Lumiere layer covers the page with moving gradient colours; the panel rises from the orb.", surfaces: ["portrait", "landscape", "tablet", "pc"], images: ["mocks-v2/png/v2-panel-portrait.png", "mocks-v2/png/v2-panel-landscape.png", "mocks-v2/png/v2-panel-tablet.png", "mocks-v2/png/v2-panel-pc.png"] },
        { step: "1.18", title: "Mock v2: hold Lumiere (listening)", status: "mock",
          notes: "Lumiere layer, Listening caption; Say it off \u2014 one microphone.", surfaces: ["portrait", "landscape", "tablet", "pc"], images: ["mocks-v2/png/v2-listening-portrait.png", "mocks-v2/png/v2-listening-landscape.png", "mocks-v2/png/v2-listening-tablet.png", "mocks-v2/png/v2-listening-pc.png"] },
        { step: "0B.5", title: "Mock v2: section names", status: "mock",
          notes: "Every part of the screen has a name (EXPERIENCE.md \u00a79).", surfaces: ["portrait", "pc"], images: ["mocks-v2/png/v2-names-naming-portrait.png", "mocks-v2/png/v2-names-naming-pc.png", "mocks-v2/png/v2-names-panel-portrait.png", "mocks-v2/png/v2-names-panel-pc.png"] },
        { step: "0B.5", title: "Mock v2: palettes", status: "mock",
          notes: "Lumiere, Warm home, Calm sky, Garden, Night, high contrast \u2014 each tints the veil and the glass.", surfaces: ["portrait"], images: ["mocks-v2/png/v2-naming-portrait.png", "mocks-v2/png/v2-naming-portrait-warm.png", "mocks-v2/png/v2-naming-portrait-sky.png", "mocks-v2/png/v2-naming-portrait-garden.png", "mocks-v2/png/v2-naming-portrait-night.png", "mocks-v2/png/v2-naming-portrait-hc.png"] },
        { step: "1.17", title: "Mock v2: effects levels", status: "mock",
          notes: "Full (blur, moving colours) \u00b7 Light (tinted, no blur) \u00b7 Solid (opaque, no motion); switchable any time on any platform.", surfaces: ["portrait"], images: ["mocks-v2/png/v2-panel-portrait.png", "mocks-v2/png/v2-panel-portrait-light.png", "mocks-v2/png/v2-panel-portrait-solid.png"] },
        { step: "1.22", title: "Mock v2: Lumiere dock in phone landscape (A, B, C)", status: "mock",
          notes: "A bottom centre of the 3D side \u00b7 B bottom centre of the screen \u00b7 C bottom-left corner.", surfaces: ["landscape"], images: ["mocks-v2/png/v2-dock-landscape-scene.png", "mocks-v2/png/v2-dock-landscape-center.png", "mocks-v2/png/v2-dock-landscape-corner.png"] },
        { step: "2.5", title: "Home: Lumiere and today's practice", status: "sketch",
          notes: "Daily practice mixes activities; each finished one is a daily achievement; Practice hub for one thing on its own.", images: ["mocks/wf-home-portrait.png", "mocks/wf-home-landscape.png", "mocks/wf-home-tablet-p.png", "mocks/wf-home-tablet-l.png", "mocks/wf-home-pc.png", "mocks/wf-home-headset.png"] },
        { step: "2.2", title: "Naming round: Lumiere offers help", status: "sketch",
          notes: "No help button. After a pause Lumiere glows ('Need a hand?'); tap Lumiere any time for the next cue.", images: ["mocks/wf-naming-round-portrait.png", "mocks/wf-naming-round-landscape.png", "mocks/wf-naming-round-tablet-p.png", "mocks/wf-naming-round-tablet-l.png", "mocks/wf-naming-round-pc.png", "mocks/wf-naming-round-headset.png"] },
        { step: "2.2", title: "Lumiere gives a cue", status: "sketch",
          notes: "Cue shown and spoken by Lumiere, one step of the ladder at a time.", images: ["mocks/wf-cue-portrait.png", "mocks/wf-cue-landscape.png", "mocks/wf-cue-tablet-p.png", "mocks/wf-cue-tablet-l.png", "mocks/wf-cue-pc.png", "mocks/wf-cue-headset.png"] },
        { step: "2.4", title: "Say it: speed and slow-down", status: "sketch",
          notes: "Slower / Normal / by sound; slows down by itself after two misses; pitch curve; one point to fix. In phone landscape the curve moves over the 3D view.", images: ["mocks/wf-say-it-portrait.png", "mocks/wf-say-it-landscape.png", "mocks/wf-say-it-tablet-p.png", "mocks/wf-say-it-tablet-l.png", "mocks/wf-say-it-pc.png", "mocks/wf-say-it-headset.png"] },
        { step: "2.7", title: "Summary told by Lumiere", status: "sketch",
          notes: "Lumiere tells it, shown and spoken; real achievements in bold; no comparison; ask by text or voice.", images: ["mocks/wf-summary-portrait.png", "mocks/wf-summary-landscape.png", "mocks/wf-summary-tablet-p.png", "mocks/wf-summary-tablet-l.png", "mocks/wf-summary-pc.png", "mocks/wf-summary-headset.png"] },
        { step: "2.7", title: "My progress (analysis)", status: "sketch",
          notes: "Per skill against your own past; Lumiere's note; words, sounds, report.", images: ["mocks/wf-analysis-portrait.png", "mocks/wf-analysis-landscape.png", "mocks/wf-analysis-tablet-p.png", "mocks/wf-analysis-tablet-l.png", "mocks/wf-analysis-pc.png", "mocks/wf-analysis-headset.png"] },
        { step: "2.2", title: "Lumiere steps in after two tries", status: "sketch",
          notes: "After 1 or 2 tries (setting) Lumiere comes by itself with the next cue; tried answers fade.", images: ["mocks/wf-step-in-portrait.png", "mocks/wf-step-in-landscape.png", "mocks/wf-step-in-tablet-p.png", "mocks/wf-step-in-tablet-l.png", "mocks/wf-step-in-pc.png", "mocks/wf-step-in-headset.png"] },
        { step: "2.13", title: "Walkthrough 1: Lumiere says hello", status: "sketch",
          notes: "Lumiere introduces itself and the app; skip any time; replay from the panel.", images: ["mocks/wf-walkthrough-1-portrait.png", "mocks/wf-walkthrough-1-landscape.png", "mocks/wf-walkthrough-1-tablet-p.png", "mocks/wf-walkthrough-1-tablet-l.png", "mocks/wf-walkthrough-1-pc.png", "mocks/wf-walkthrough-1-headset.png"] },
        { step: "2.13", title: "Walkthrough 2: how to answer", status: "sketch",
          notes: "Spotlight on tap, type and talk; the user tries once.", images: ["mocks/wf-walkthrough-2-portrait.png", "mocks/wf-walkthrough-2-landscape.png", "mocks/wf-walkthrough-2-tablet-p.png", "mocks/wf-walkthrough-2-tablet-l.png", "mocks/wf-walkthrough-2-pc.png", "mocks/wf-walkthrough-2-headset.png"] }
      ]
    },
    {
      id: "3", name: "Practice breadth",
      goal: "Six games, smart Home, Reading Room basics, first role-plays, pronunciation coach.",
      cards: [
        { step: "3.0", title: "Practice hub", status: "sketch",
          notes: "Practise one thing on its own, grouped by skill; the games grow over time.", images: ["mocks/wf-practice-hub-portrait.png", "mocks/wf-practice-hub-landscape.png", "mocks/wf-practice-hub-tablet-p.png", "mocks/wf-practice-hub-tablet-l.png", "mocks/wf-practice-hub-pc.png", "mocks/wf-practice-hub-headset.png"] },
        { step: "3.6", title: "Item card (smart Home)", status: "sketch",
          notes: "Any object: What is it? / Say its name / Use it.", images: ["mocks/wf-item-card-portrait.png", "mocks/wf-item-card-landscape.png", "mocks/wf-item-card-tablet-p.png", "mocks/wf-item-card-tablet-l.png", "mocks/wf-item-card-pc.png", "mocks/wf-item-card-headset.png"] },
        { step: "3.8", title: "Reading Room: reader", status: "sketch",
          notes: "Read-along highlight, tap a word, read aloud, slower, a question.", images: ["mocks/wf-reader-portrait.png", "mocks/wf-reader-landscape.png", "mocks/wf-reader-tablet-p.png", "mocks/wf-reader-tablet-l.png", "mocks/wf-reader-pc.png", "mocks/wf-reader-headset.png"] },
        { step: "3.10", title: "Role-play at the counter", status: "sketch",
          notes: "Goal card; choose or say it your way; help fades; Lumiere hint; switch roles.", images: ["mocks/wf-roleplay-portrait.png", "mocks/wf-roleplay-landscape.png", "mocks/wf-roleplay-tablet-p.png", "mocks/wf-roleplay-tablet-l.png", "mocks/wf-roleplay-pc.png", "mocks/wf-roleplay-headset.png"] },
        { step: "3.1", title: "Game: Find", status: "sketch",
          notes: "Find the kettle in the room; producing mode asks what you found.", images: ["mocks/wf-game-find-portrait.png", "mocks/wf-game-find-landscape.png", "mocks/wf-game-find-tablet-p.png", "mocks/wf-game-find-tablet-l.png", "mocks/wf-game-find-pc.png", "mocks/wf-game-find-headset.png"] },
        { step: "3.2", title: "Game: Match attributes", status: "sketch",
          notes: "Something red: pick it or name it; several answers can be right.", images: ["mocks/wf-game-match-portrait.png", "mocks/wf-game-match-landscape.png", "mocks/wf-game-match-tablet-p.png", "mocks/wf-game-match-tablet-l.png", "mocks/wf-game-match-pc.png", "mocks/wf-game-match-headset.png"] },
        { step: "3.3", title: "Game: Category sorting", status: "sketch",
          notes: "Tap a thing, then a box, or say 'bread is food'.", images: ["mocks/wf-game-sort-portrait.png", "mocks/wf-game-sort-landscape.png", "mocks/wf-game-sort-tablet-p.png", "mocks/wf-game-sort-tablet-l.png", "mocks/wf-game-sort-pc.png", "mocks/wf-game-sort-headset.png"] },
        { step: "3.4", title: "Game: Story telling", status: "sketch",
          notes: "Hear the story, put it in order, tell it back.", images: ["mocks/wf-game-story-portrait.png", "mocks/wf-game-story-landscape.png", "mocks/wf-game-story-tablet-p.png", "mocks/wf-game-story-tablet-l.png", "mocks/wf-game-story-pc.png", "mocks/wf-game-story-headset.png"] },
        { step: "3.5", title: "Game: Object manipulation", status: "sketch",
          notes: "Put the cup on the table: choose object, then place.", images: ["mocks/wf-game-manipulate-portrait.png", "mocks/wf-game-manipulate-landscape.png", "mocks/wf-game-manipulate-tablet-p.png", "mocks/wf-game-manipulate-tablet-l.png", "mocks/wf-game-manipulate-pc.png", "mocks/wf-game-manipulate-headset.png"] },
        { step: "3.1", title: "Find it from the inside (first person)", status: "sketch",
          notes: "Go into the kitchen as a character and find the kettle. PC: arrow keys or WASD with the mouse, or click to go. Phone and tablet: move the device to look (or drag), tap a spot to go.", surfaces: ["portrait", "landscape", "tablet", "pc", "headset"], images: ["mocks/wf-xr-find-lifesize-portrait.png", "mocks/wf-xr-find-lifesize-landscape.png", "mocks/wf-xr-find-lifesize-tablet-p.png", "mocks/wf-xr-find-lifesize-tablet-l.png", "mocks/wf-xr-find-lifesize-pc.png", "mocks/wf-xr-find-lifesize-headset.png"] },
        { step: "3.14", title: "Inspect up close", status: "sketch",
          notes: "Pick up, turn and explore any object; its parts are named.", surfaces: ["portrait", "landscape", "tablet", "pc", "headset"], images: ["mocks/wf-xr-inspect-portrait.png", "mocks/wf-xr-inspect-landscape.png", "mocks/wf-xr-inspect-tablet-p.png", "mocks/wf-xr-inspect-tablet-l.png", "mocks/wf-xr-inspect-pc.png", "mocks/wf-xr-inspect-headset.png"] }
      ]
    },
    {
      id: "4", name: "Personal learning",
      goal: "Level check, words over days, personal words, memory, daily plan, deeper reading.",
      cards: [
        { step: "4.8", title: "Chat with Lumiere", status: "idea",
          notes: "NEEDS REWORK (author, 2026-12-17): the current sketch is not right; to be redesigned later. Requirements stay: shown and spoken, real 3D objects, practice from the talk.", images: ["mocks/wf-chat-portrait.png", "mocks/wf-chat-landscape.png", "mocks/wf-chat-tablet-p.png", "mocks/wf-chat-tablet-l.png", "mocks/wf-chat-pc.png", "mocks/wf-chat-headset.png"] },
        { step: "4.1", title: "Level check", status: "sketch",
          notes: "About 5 minutes, no right or wrong, can stop; repeated monthly.", images: ["mocks/wf-level-check-portrait.png", "mocks/wf-level-check-landscape.png", "mocks/wf-level-check-tablet-p.png", "mocks/wf-level-check-tablet-l.png", "mocks/wf-level-check-pc.png", "mocks/wf-level-check-headset.png"] },
        { step: "4.7", title: "Lumiere's daily plan and week", status: "sketch",
          notes: "Plan from what was hard; days shown as done, no broken streaks.", images: ["mocks/wf-daily-plan-portrait.png", "mocks/wf-daily-plan-landscape.png", "mocks/wf-daily-plan-tablet-p.png", "mocks/wf-daily-plan-tablet-l.png", "mocks/wf-daily-plan-pc.png", "mocks/wf-daily-plan-headset.png"] },
        { step: "4.10", title: "Reading Room shelf", status: "sketch",
          notes: "Words, everyday texts, stories, magazine, easy news, saved words.", images: ["mocks/wf-reading-shelf-portrait.png", "mocks/wf-reading-shelf-landscape.png", "mocks/wf-reading-shelf-tablet-p.png", "mocks/wf-reading-shelf-tablet-l.png", "mocks/wf-reading-shelf-pc.png", "mocks/wf-reading-shelf-headset.png"] }
      ]
    },
    {
      id: "5", name: "AR and the real world",
      goal: "AR on phone and tablet after 3D is right: place on a surface, investigate, characters in the room, twins, the map.",
      cards: [
        { step: "5.1", title: "AR: put the scene on a surface", status: "sketch",
          notes: "Find a surface, tap to place; pinch to resize, twist to turn; back to 3D any time.", surfaces: ["ar", "headset"], images: ["mocks/wf-ar-place-phone-ar.png", "mocks/wf-ar-place-tablet-ar.png", "mocks/wf-ar-place-headset.png"] },
        { step: "5.3", title: "AR: investigate the scene", status: "sketch",
          notes: "Walk around the table with the device; tap objects; 'no physical movement' turns the scene by touch.", surfaces: ["ar", "headset"], images: ["mocks/wf-ar-investigate-phone-ar.png", "mocks/wf-ar-investigate-tablet-ar.png", "mocks/wf-ar-investigate-headset.png"] },
        { step: "5.6", title: "Real objects and their twins", status: "sketch",
          notes: "Scan; 'I found a cup \u2014 is that right?'; own objects become personal words.", surfaces: ["ar", "headset"], images: ["mocks/wf-xr-twins-phone-ar.png", "mocks/wf-xr-twins-tablet-ar.png", "mocks/wf-xr-twins-headset.png"] },
        { step: "5.9", title: "The map", status: "sketch",
          notes: "On the table in AR and XR; explorable in 3D when immersive; a normal flat map elsewhere.", surfaces: ["portrait", "landscape", "ar", "tablet", "pc", "headset"], images: ["mocks/wf-xr-map-portrait.png", "mocks/wf-xr-map-landscape.png", "mocks/wf-xr-map-phone-ar.png", "mocks/wf-xr-map-tablet-p.png", "mocks/wf-xr-map-tablet-l.png", "mocks/wf-xr-map-tablet-ar.png", "mocks/wf-xr-map-pc.png", "mocks/wf-xr-map-headset.png"] }
      ]
    },
    {
      id: "6", name: "More scenarios",
      goal: "City, shops and services, school, farm, transport and driving.",
      cards: [
        { step: "6.2", title: "City streets", status: "sketch",
          notes: "Signs, directions, places.", images: ["mocks/wf-scn-city-portrait.png", "mocks/wf-scn-city-landscape.png", "mocks/wf-scn-city-tablet-p.png", "mocks/wf-scn-city-tablet-l.png", "mocks/wf-scn-city-pc.png", "mocks/wf-scn-city-headset.png"] },
        { step: "6.3", title: "Shops and services", status: "sketch",
          notes: "Caf\u00e9, shop, pharmacy, bank, post office, doctor's desk.", images: ["mocks/wf-scn-services-portrait.png", "mocks/wf-scn-services-landscape.png", "mocks/wf-scn-services-tablet-p.png", "mocks/wf-scn-services-tablet-l.png", "mocks/wf-scn-services-pc.png", "mocks/wf-scn-services-headset.png"] },
        { step: "6.6", title: "Transport and driving", status: "sketch",
          notes: "Timetables, tickets, road signs.", images: ["mocks/wf-scn-transport-portrait.png", "mocks/wf-scn-transport-landscape.png", "mocks/wf-scn-transport-tablet-p.png", "mocks/wf-scn-transport-tablet-l.png", "mocks/wf-scn-transport-pc.png", "mocks/wf-scn-transport-headset.png"] },
        { step: "6.3", title: "At the bank, from the inside", status: "sketch",
          notes: "Queue, walk to the counter, use the cash machine; first person on every device; life-size on headsets.", surfaces: ["portrait", "landscape", "tablet", "pc", "headset"], images: ["mocks/wf-xr-bank-lifesize-portrait.png", "mocks/wf-xr-bank-lifesize-landscape.png", "mocks/wf-xr-bank-lifesize-tablet-p.png", "mocks/wf-xr-bank-lifesize-tablet-l.png", "mocks/wf-xr-bank-lifesize-pc.png", "mocks/wf-xr-bank-lifesize-headset.png"] }
      ]
    },
    {
      id: "7", name: "Ready to share",
      goal: "Secure, licensed, private, reviewed; onboarding for others.",
      cards: [
        { step: "7.5", title: "First run for a new user", status: "sketch",
          notes: "Who is it for, text size, easier hand; then the walkthrough.", images: ["mocks/wf-onboarding-portrait.png", "mocks/wf-onboarding-landscape.png", "mocks/wf-onboarding-tablet-p.png", "mocks/wf-onboarding-tablet-l.png", "mocks/wf-onboarding-pc.png", "mocks/wf-onboarding-headset.png"] },
        { step: "7.3", title: "Consent and privacy", status: "sketch",
          notes: "Practice stays on the device; recordings off unless chosen.", images: ["mocks/wf-consent-portrait.png", "mocks/wf-consent-landscape.png", "mocks/wf-consent-tablet-p.png", "mocks/wf-consent-tablet-l.png", "mocks/wf-consent-pc.png", "mocks/wf-consent-headset.png"] }
      ]
    },
    {
      id: "8", name: "XR headsets",
      goal: "Last step, designed from the start: life-size places, hands and controllers, walking.",
      cards: [
        { step: "8.3", title: "Hands: point and pinch", status: "sketch",
          notes: "Native hand tracking on the headset; pinch ring; controllers and gaze remain.", surfaces: ["headset"], images: ["mocks/wf-xr-hands-headset.png"] },
        { step: "8.4", title: "How would you like to move?", status: "sketch",
          notes: "Walk in my room, walk in a clear space, or stay seated; 'no physical movement' rules out walking.", surfaces: ["headset"], images: ["mocks/wf-xr-move-choice-headset.png"] }
      ]
    },
    {
      id: "Later", name: "Later and experimental",
      goal: "Ideas kept for after the prototype, designed early so they fit.",
      cards: [
        { step: "Later", title: "Friends and team practice (experimental)", status: "sketch",
          notes: "Off by default; share only what you choose; celebrations, never rankings; team activities.", images: ["mocks/wf-friends-portrait.png", "mocks/wf-friends-landscape.png", "mocks/wf-friends-tablet-p.png", "mocks/wf-friends-tablet-l.png", "mocks/wf-friends-pc.png", "mocks/wf-friends-headset.png"] },
        { step: "Later", title: "A virtual pet that talks", status: "sketch",
          notes: "A pet in the user's own room that asks for things by name.", surfaces: ["ar", "headset"], images: ["mocks/wf-xr-pet-phone-ar.png", "mocks/wf-xr-pet-tablet-ar.png", "mocks/wf-xr-pet-headset.png"] },
        { step: "Later", title: "PC webcam hands (experimental)", status: "sketch",
          notes: "Off by default; mouse and keyboard stay the main input on PC.", surfaces: ["pc"], images: ["mocks/wf-pc-webcam-hands-pc.png"] }
      ]
    },
    {
      id: "Art", name: "Art direction",
      goal: "Low-poly, flat, calm and friendly.",
      cards: [
        { step: "Art", title: "Palette and mood", status: "idea", notes: "Palette swatches, lighting mood, 3 to 5 references.", images: [] },
        { step: "Art", title: "Home objects pass", status: "idea", notes: "Before/after of the objects used in phase 2.", images: [] }
      ]
    }
  ],

  journeys: [
    {
      title: "A naming session (phone portrait)",
      frames: [
        { step: "2.5", title: "Lumiere greets",   caption: "Today's practice is offered; start by tap, text or voice.", image: "mocks/wf-home-portrait.png" },
        { step: "2.2", title: "What is this?",    caption: "Choose, type or say the word.", image: "mocks/wf-naming-round-portrait.png" },
        { step: "2.2", title: "Lumiere helps",    caption: "After a pause Lumiere offers help; one cue at a time.", image: "mocks/wf-cue-portrait.png" },
        { step: "2.4", title: "Say it",           caption: "Hear the model, say it, see one thing to improve.", image: "mocks/wf-say-it-portrait.png" },
        { step: "2.7", title: "Summary",          caption: "Lumiere tells what went well; the hard word comes back tomorrow.", image: "mocks/wf-summary-portrait.png" },
        { step: "2.7", title: "My progress",      caption: "Your own progress per skill, never compared with others.", image: "mocks/wf-analysis-portrait.png" }
      ]
    },
    {
      title: "First day with Lumiere",
      frames: [
        { step: "7.5",  title: "Set up",               caption: "Who it is for, text size, easier hand.", image: "mocks/wf-onboarding-portrait.png" },
        { step: "2.13", title: "Lumiere says hello",   caption: "Lumiere introduces itself and the app.", image: "mocks/wf-walkthrough-1-portrait.png" },
        { step: "2.13", title: "How to answer",        caption: "Tap, type or talk — try it once.", image: "mocks/wf-walkthrough-2-portrait.png" },
        { step: "4.1",  title: "A short check",        caption: "Five friendly minutes to find the level.", image: "mocks/wf-level-check-portrait.png" },
        { step: "2.5",  title: "Today's practice",     caption: "Lumiere offers the first practices.", image: "mocks/wf-home-portrait.png" },
        { step: "2.7",  title: "Summary",              caption: "Lumiere tells what went well.", image: "mocks/wf-summary-portrait.png" }
      ]
    },
    {
      title: "Reading the news",
      frames: [
        { step: "4.8",  title: "\"Let's read something\"", caption: "Asked by voice or text.", image: "mocks/wf-chat-portrait.png" },
        { step: "4.10", title: "Pick from the shelf",  caption: "Calm topics, the user's level.", image: "mocks/wf-reading-shelf-portrait.png" },
        { step: "3.8",  title: "Read along, tap a word, answer", caption: "Words light up; meaning, picture, sound; one question.", image: "mocks/wf-reader-portrait.png" }
      ]
    },
    {
      title: "At the bank counter",
      frames: [
        { step: "6.3",  title: "Choose a place",       caption: "The bank.", image: "mocks/wf-scn-services-portrait.png" },
        { step: "3.10", title: "Goal and first line",  caption: "\"Take out 50 pounds\"; choose or say it your way; Lumiere hints when asked.", image: "mocks/wf-roleplay-portrait.png" },
        { step: "2.7",  title: "Summary, then switch roles", caption: "What went well; now you are the employee.", image: "mocks/wf-summary-portrait.png" }
      ]
    }
  ]
};

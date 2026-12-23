# Lumiere — Design folder

Sketches, mocks and the storyboard that connects them to the plan (`../ROADMAP.md`).

| Folder / file | What goes there |
|---|---|
| `sketches/` | Quick drawings, photos of paper sketches, FigJam/Miro exports |
| `mocks/` | Screen mocks (Figma exports, screenshots of prototypes) |
| `references/` | Inspiration: low-poly flat art, Siri-like orb motion, reader layouts |
| `design-options.html` | **Design discussion page**: palettes, high-contrast themes, Lumiere's orb styles, type, shape and spacing — with the decisions table |
| `board-data.js` | The list of cards (by plan phase and step) and journeys (user stories as frames) |
| `storyboard.html` | Open in a browser to see everything; works offline. `?view=journeys` or `?view=2` opens a view directly |
| `wireframes/wireframes.html` | Low-fidelity wireframes, one screen per `?screen=` for each `&surface=` (pc, tablet-l, tablet-p, portrait, landscape, phone-ar, tablet-ar, headset) |
| `wireframes/render.sh` | Renders every wireframe for every surface to `mocks/wf-<screen>-<surface>.png` with headless Chrome: `bash docs/Design/wireframes/render.sh` |

**Add a picture:** save it as `sketches/<step>-<short-name>.png` (for example `sketches/b4-orb-states.png`), then add the path to that card's `images` list in `board-data.js`, and set its `status` (idea → sketch → mock → approved → built).

**Add a journey frame:** set `image` on a frame in `journeys`.

**Rule:** every screen or interaction gets a picture here before it is built; the implementer builds against the approved picture.

This folder is outside `Assets/`, so Unity does not import the images.

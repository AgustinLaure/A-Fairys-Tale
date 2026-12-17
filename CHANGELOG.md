# Changelog

## [1.0.0] - 2026-12-17

### New

- Voiced narrator.
- Main theme, level music and win/lose music.
- Ambient sounds, with birdsong.
- Sound effects for grabbing, dropping, crafting, origamis, footsteps, jumps and landings.
- Sounds for the mole, mushroom, aircraft, frog and page transitions.
- Level button and main menu sounds.
- Level progression.
- Retry and back buttons.
- Aircraft aim line.
- Crane folding data.
- Resolution stretching.
- Toggle to zoom out during transitions.
- Exit game animation.
- Paper art on the folding level.

### Changes

- Completing an origami now advances to the next level automatically.
- Disabled the folding level's Next button in release builds.
- Removed prop teleportability.
- Added an origami craft restriction.
- Updated credits.
- Updated the loading screen.
- Background for page transitions.
- Continue text on the cover.
- Remaining art for the controls screen.
- Adjusted the version number position.
- Adjusted the mute button size.
- Updated aircraft data.
- Updated frog folding instructions.
- Fixed minor bugs.
- Fixed mute.
- Fixed grab and drop sounds.
- Fixed losing screen fonts.
- Fixed aircraft rotation.
- Fixed audio when transitioning scenes.
- Fixed music transitions.

## [0.13.0] - 2026-12-01

### New

- Page transitions between scenes.
- Cover and back cover images.

### Changes

- Animated loading screen transition.
- Updated the folding level texture.
- Added color to fold data.
- Font for the level entrances.
- Fixed folding level text on transition.
- Fixed loading screen wait time.
- Fixed a crane bug.
- Fixed result screen overlapping.
- Fixed a credits bug.
- Fixed narrator dialogue order.
- Player no longer stays suspended on top of the mole collider.
- Crumpled origamis can be dropped again.
- Fixed player flickering when aiming right above its head.
- Fixed the reversed aircraft sprite.

## [0.12.0] - 2026-11-24

### New

- Narrator texts.
- Fox level lose condition and text.
- Fox level introduction art.
- Bird level introduction.
- Exit button.

### Changes

- Art for the main menu, pause, controls, loading and win screens.
- Updated background art.
- Reworked the folding UI steps, labels and fonts.
- Removed the folding reference image.
- Added a limit to folds and active faces.
- Changed the credits back button opacity.
- Updated the product name to the full game name.
- Fixed the mute button.
- Fixed a level transition bug.
- Fixed an origami dropping bug.

## [0.11.0] - 2026-11-17

### New

- Art result screen.
- Paper shadows.

### Changes

- Updated the credits video.
- Minor bug fixes.
- Added background and font colors.
- Different level markers.
- Extended loading screen time.
- Fixed a loading screen bug.
- Added level two map limits.
- Adjusted aircraft folding.
- Player collisions now use continuous detection.
- Fixed transparencies in level two's second layer.
- Fixed a prop bug.
- Fixed the level two giant mushroom bug.
- Updated paper rendering.

## [0.10.0] - 2026-11-11

### New

- Splash screen.
- Narrative levels.
- Narrator.
- Game logo and company name.
- Credits video.
- Controls screen.
- Loading screen.
- Audio mute toggle.
- Menu music (placeholder).
- Brown bush art.

### Changes

- Rebuilt the pause screen.
- Redesigned main menu layout.
- Level buttons added to the main menu.
- Refreshed event and level art.
- Adjusted transparency in level two.
- Adjusted level and limit colliders.
- Adjusted moss zones.
- Adjusted bush drops.
- Fixed level two portals.
- Fixed player drift.
- Fixed an inventory bug.
- Fixed a mole puzzle bug.
- Fixed UI scaling at different resolutions.
- Fixed level two bugs.

## [0.9.0] - 2026-11-03

### New

- Win and lose screens.
- Per-level win and lose conditions.
- Mole puzzle, with a harder difficulty.
- Big mushroom.
- Dynamic shape folding, including folding the crane.
- Frog level added to the main menu.
- Aircraft folding instructions.
- Animations for the bunny, fox and mushroom.

### Changes

- Updated fold input.
- Updated the folding scene background.
- Version info moved to the main menu.
- Fixed folding end crash.
- Fixed crane visual bugs.
- Fixed reload scene bug.

## [0.8.0] - 2026-10-27

### New

- Folding level, with folding instructions and layer transitions.
- Crane origami.
- Trace for the crane origami.
- Level two background, layout and main events.
- Fox event for level two (placeholder art).
- Bunny event for level two (placeholder art).

### Changes

- Objective figure now matches the loaded level.
- Fixed wrong transparency when handling props.
- Fixed the pause screen.
- Fixed player pause handling.

## [0.7.0] - 2026-10-20

### New

- Bookmark interaction.
- New mechanics in Level One (prop layers, teleport, water pipe).

### Changes

- Fade transition no longer gives an error when carrying a prop to the next layer.
- Updated collision across Level One's three layers.
- Player can perform actions again when standing on certain terrains.
- Frog launches in the correct orientation.
- Stick no longer floats when the player collides while at rest.
- Props no longer collide incorrectly while fast travelling.
- Props no longer keep a wrong scale when instanced from the PropPool.
- Fixed level data load.

## [0.6.2] - 2026-10-14

### Changes

- Fade transition no longer gives an error when carrying a prop to the next layer.

## [0.6.1] - 2026-10-13

### Changes

- Fixed global lighting.

## [0.6.0] - 2026-10-12

### New

- Water pipe.
- Moss.
- Prop highlighting when pickable.
- Player and prop respawn system.

### Changes

- Improved bird animation flow.
- Layer transitions now fade and smooth the camera.
- Fixed animation transitions.

## [0.5.2] - 2026-10-06

### New

- Water flower.
- Cobweb.
- Nest.

## [0.5.1] - 2026-10-06

## [0.5.0] - 2026-10-07

### New

- Level One with branch layers connected by portals.
- Teleporting between layers.
- Player movement with jump.
- Pick up, drop and craft actions.
- Frog and aircraft origami.
- Bird and squirrel characters.
- Main menu.
- Pause menu.
- Craft HUD feedback and version HUD.
- Branch art, background and foreground elements.
- Bush.

### Bug Fixes

- TRELLO-8 Lógica de movimiento del personaje.

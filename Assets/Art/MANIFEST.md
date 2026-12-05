# MANIFEST — Rickshaw Fleet Empire C_art

Staging: `rickshaw_github_stage/C_art/` — Unity project ke `Assets/`
folder mein copy karne ke liye tayyar art assets.
Source pack: `RickshawFleetEmpire_Assets.zip` (41 MB, verified) — original
pack modify **nahi** kiya gaya; sirf neeche wali files chun kar copy ki gayin.

**Totals:** 119 files, 24,746,858 bytes (23.6 MiB) — 25 MB cap ke andar.
- FBX: 53 | GLB: 7 | PNG: 31 | TTF: 8 | OGG: 14 | License .txt: 4 | .md docs: 2
- Models: 60 files (53 FBX + 7 GLB) | Icons: 31 PNG | Fonts: 8 TTF | Audio: 14 OGG (3 Music + 11 SFX)

**Size control ke liye kiye gaye changes (original se farq):**
1. Music re-encode: `bgm_city_normal.mp3` aur `bgm_menu.mp3` (320 kbps,
   7.8 MB + 8.1 MB) → OGG Vorbis 48 kbps (`bgm_city_normal.ogg`,
   `bgm_menu.ogg`); `bgm_event_rush.ogg` bhi 48 kbps par re-encode.
   Teeno tracks ~3.9 MB se ~2.9 MB ho gaye. Unity OGG ko directly
   support karta hai.
2. PNG lossless recompress (PIL, optimize=True): same pixels, ~96 KB bacha.
3. Fonts: sirf static weights liye — 3 Variable fonts
   (`Baloo2-Variable`, `Fredoka-Variable`, `NotoSansDevanagari-Variable`)
   skip kiye, wohi weights static files mein maujood hain.
4. Skip kiye (size / duplicate): Kenney Car Kit se `police.fbx`,
   `ambulance.fbx`, `garbage-truck.fbx`; SFX `sfx_vehicle_horn.mp3`
   (horn ka duplicate — `sfx_rickshaw_horn.ogg` rakha hai);
   Polyfork `baggage-cart` aur `cash_counting_machine` GLB (task mein
   nahi maange gaye thay).

**Credits screen mein zaroor dikhayein (CC-BY / OFL):**
> "3D models: Kenney (CC0), Quaternius (CC0). Icons from game-icons.net —
> truck, gas-pump & road by Delapouite, cash & padlock by Lorc, CC-BY 3.0.
> Sound effects by vinish.dev, CC BY 4.0. Music: Alex Morgan, CC BY 4.0.
> Poly Pizza models CC-BY as listed in credits.txt. Models by
> polyfork.dev, CC BY 4.0."

---

## 1. Kenney — CC0 1.0 (https://kenney.nl/assets)
Source pack: City Kit (Roads), City Kit (Suburban), Nature Kit, Car Kit.
Credit zaroori nahi (CC0), phir bhi credit dein.

| File | Source pack |
|---|---|
| `Models/Kenney_Roads/` (20 FBX) | Kenney City Kit (Roads) |
| road-straight, road-bend, road-crossroad, road-intersection, road-roundabout, road-curve, road-crossing, road-end, road-side, road-split, road-square, road-driveway-single, road-bridge, road-side-entry, road-side-exit, traffic-light, traffic-light-hanging, light-curved, light-square, road-sign-stop | |
| `Models/Kenney_Suburban/` (8 FBX) | Kenney City Kit (Suburban) |
| fence, fence-low, path-long, path-short, planter, tree-large, tree-small, driveway-short | |
| `Models/Kenney_Nature/` (12 FBX) | Kenney Nature Kit |
| tree_default, tree_detailed, tree_oak, tree_palm, tree_pineDefaultA, tree_pineTallA, tree_simple, tree_small, tree_tall, plant_bush, plant_bushLarge, grass | |
| `Models/Kenney_CarKit/` (7 FBX) | Kenney Car Kit |
| sedan, taxi, van, truck, delivery, suv, firetruck | |
| `Models/Kenney_Roads/LICENSE-kenney.txt` | Kenney license text |

## 2. Quaternius — CC0 1.0 (https://quaternius.com)
Source: "Ultimate Animated Character Pack" (Nov 2019). Credit zaroori nahi.

| File | Source pack |
|---|---|
| `Models/Quaternius/driver_01.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/driver_02.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/passenger_market.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/passenger_student.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/passenger_traveler.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/passenger_eid.fbx` | Quaternius Ultimate Animated Character Pack |
| `Models/Quaternius/LICENSE-quaternius.txt` | License note |

## 3. Poly Pizza — CC-BY 3.0 (https://poly.pizza)
Credit **zaroori** hai — Settings > Credits screen mein naam + link dein.

| File | Author / Source | License |
|---|---|---|
| `Models/Poly/gas-station.glb` | Alex Safayan — https://poly.pizza/m/7rUkCX-AIR2 | CC-BY 3.0 |
| `Models/Poly/cash-register.glb` | Poly by Google — https://poly.pizza/m/crXBxFOkCIp | CC-BY 3.0 |
| `Models/Poly/motorcycle.glb` | Poly Pizza contributors — https://poly.pizza | CC-BY 3.0 |
| `Models/Poly/LICENSE-poly-pizza.txt` | License note | — |

## 4. Polyfork — CC-BY 4.0 (https://polyfork.dev)
Credit **zaroori** hai.

| File | Author / Source | License |
|---|---|---|
| `Models/Poly/airplane_single_engine.glb` | polyfork.dev | CC-BY 4.0 |
| `Models/Poly/luggage-trolley-0bb740.glb` | polyfork.dev | CC-BY 4.0 |
| `Models/Poly/umbrella_bangasa.glb` | polyfork.dev | CC-BY 4.0 |
| `Models/Poly/lantern_hooded.glb` | polyfork.dev | CC-BY 4.0 |
| `Models/Poly/LICENSE-polyfork.txt` | License note | — |

## 5. Icons / Logo / Backgrounds — is game ke liye banaye gaye (AI-generated)
Koi attribution zaroori nahi.

| File | Source |
|---|---|
| `Icons/Logo/game_logo.png` (1024x512) | Generated logo |
| `Icons/Logo/app_icon.png` (512x512) | Generated app icon |
| `Icons/Backgrounds/title_bg.png` (1920x1080) | Generated title background |
| `Icons/HUD/` (25 PNG, 256x256) | Generated HUD icons: bubble_speech, emoji_fire, emoji_happy, emoji_heart, icon_2x_boost, icon_bonus_surge, icon_capacity, icon_close, icon_coin, icon_driver, icon_event_eid, icon_gift_cash, icon_lock, icon_pause, icon_rickshaw, icon_road_deploy, icon_settings, icon_sound_off, icon_sound_on, icon_speed, icon_unlock, icon_watch_ad, icon_weather_rain, icon_weather_sun, progress_ring |
| `Icons/Routes/` (3 PNG) | Generated route icons: route_airport, route_market, route_university |

Note: pack mein maujood game-icons.net ke 5 SVG icons
(truck, gas-pump, road, cash, padlock — Delapouite / Lorc, CC-BY 3.0)
is staging mein copy **nahi** kiye gaye; agar baad mein add karein to
un ka credit dena zaroori hai.

## 6. Fonts — SIL Open Font License 1.1 (https://fonts.google.com)
Google Fonts contributors. OFL credit zaroori nahi, license text
font files ke andar embedded hai.

| File | Family |
|---|---|
| `Fonts/Baloo2-Bold.ttf`, `Baloo2-ExtraBold.ttf` | Baloo 2 |
| `Fonts/Fredoka-Bold.ttf` | Fredoka |
| `Fonts/Poppins-Bold.ttf`, `Poppins-Medium.ttf`, `Poppins-SemiBold.ttf` | Poppins |
| `Fonts/NotoSansDevanagari-Bold.ttf`, `NotoSansDevanagari-Regular.ttf` | Noto Sans Devanagari |

## 7. Audio — Music

| File | Author / Source | License |
|---|---|---|
| `Audio/Music/bgm_city_normal.ogg` (48 kbps, re-encoded from 320 kbps MP3) | Alex Morgan / Krishna Bansuri — https://freemusicarchive.org | CC-BY 4.0 |
| `Audio/Music/bgm_menu.ogg` (48 kbps, re-encoded from 320 kbps MP3) | Alex Morgan / Krishna Bansuri — https://freemusicarchive.org | CC-BY 4.0 |
| `Audio/Music/bgm_event_rush.ogg` (48 kbps, re-encoded) — "Before The World Falls Apart" | Gena Sealov — https://opengameart.org | CC0 1.0 |

## 8. Audio — SFX (11 files)

| File | Author / Source | License |
|---|---|---|
| `Audio/SFX/sfx_rickshaw_horn.ogg` (horn) | vinish.dev — https://vinish.dev/free-sound-effects | CC-BY 4.0 |
| `Audio/SFX/sfx_coin_collect.ogg` (coin) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_coins_pile.ogg` (coin) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_ui_click.ogg` (UI click) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_unlock_route.ogg` (unlock) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_upgrade.ogg` (upgrade) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_rain_ambience.ogg` (rain) | WuxiaScrub / kindland — https://opengameart.org (pack credits mein vinish.dev bhi listed) | CC0 1.0 |
| `Audio/SFX/sfx_thunder.ogg` (thunder) | WuxiaScrub / kindland — https://opengameart.org (pack credits mein vinish.dev bhi listed) | CC0 1.0 |
| `Audio/SFX/sfx_event_alert.ogg` (event alert) | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_level_up.ogg` | vinish.dev | CC-BY 4.0 |
| `Audio/SFX/sfx_route_complete.ogg` | vinish.dev | CC-BY 4.0 |

## 9. Prefab notes
`Assets/Prefabs/README.md` — 7 prefabs (RickshawPlaceholder, Driver,
Passenger, CashBundle, MarketStall, UniversityGate, AirportTerminal):
har prefab kya hoga, kis model se banega, aur `SceneBuilder` /
`RickshawBuilder` ka hawala. Koi .prefab binary nahi banaya gaya.

## 10. Missing — is staging mein NAHI hai (baad mein download karna hai)
- Hero rickshaw model: Sketchfab "Autorikshaw - Indian Tuk Tuk" by
  bhagathartworks, CC-BY 4.0, https://sketchfab.com/3d-models/autorikshaw-indian-tuk-tuk-5775d012693741008acff9dad410e92d
  (free Sketchfab login chahiye; credit dena zaroori hoga).
- Mixamo animations (Adobe account chahiye), alag money-stack model,
  alag market-stall model, bus model.

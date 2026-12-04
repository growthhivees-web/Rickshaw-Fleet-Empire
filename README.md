# Rickshaw Fleet Empire — Unity Setup

> Roman Urdu + English — GitHub repo, Unity project aur pehla Android APK build.

## Game kya hai?

**Rickshaw Fleet Empire** — Arcade Idle Avatar game (Option A).

- Player auto rickshaw driver hai: sawaariyan uthao, paisa kamao, fleet badhao.
- 3 routes: **Bada Bazaar Market** / **City University Campus** / **Metro International Airport**.
- Coins se naye rickshaw, driver aur upgrade khareedo.
- Ad dekh kar bonus coins — AdMob **test IDs** se, real ads nahi.
- Language: Hinglish + Roman Urdu labels. Platform: Android, portrait 9:16.

## Requirements

| Cheez | Version |
|---|---|
| Unity Editor | **2022.3 LTS** |
| Render Pipeline | **URP** 14.0.x |
| Android Build Support | Unity Hub se: Android SDK & NDK + OpenJDK |
| Git / GitHub | Free account kaafi hai |
| Unity account | Free Personal license kaafi hai |
| Google Mobile Ads | `GoogleMobileAds-v11.7.0.unitypackage` (asset pack mein) |

Koi paid cheez nahi chahiye.

## Repo banayein (GitHub)

1. GitHub → **New repository** → naam `rickshaw-fleet-empire` → **Create repository**.
2. Is `B_config` folder ki saari files repo ki root mein copy karein.
3. `Library/`, `Temp/`, build output kabhi commit mat karein (`.gitignore` mein hain).

## Unity mein kholein

1. Unity Hub → **Open** → repo folder chunein → Unity 2022.3 LTS.
2. **Pehla khulna setup time lega** — Library banegi, packages download honge. Ye normal hai.
3. URP check: **Edit → Project Settings → Graphics** → `UniversalRenderPipelineAsset` hona chahiye.
4. **File → Build Settings → Android → Switch Platform**.
5. Package name: `com.digitalbrandhive.rickshawfleetempire`, version `1.0.0`, portrait.

## Assets import karein

1. `RickshawFleetEmpire_Assets.zip` unzip karke folders `Assets/` mein copy karein.
2. **Assets → Import Package → Custom Package** → `GoogleMobileAds-v11.7.0.unitypackage`.
3. AdMob Android App ID (REAL): `ca-app-pub-8429524595311542~7743200479`
4. Test IDs (sirf testing):
   - Banner: `ca-app-pub-8429524595311542/1868232273`
   - Rewarded: `ca-app-pub-8429524595311542/6160499375 (REAL)`
   - Interstitial: `ca-app-pub-8429524595311542/6430118802`
   - App Open: `(abhi nahi bana)`

> Real AdMob account / real IDs abhi nahi hain. Jab milenge tabhi test IDs replace karein.

## Pehla build

**Local:** File → Build Settings → Android → Build. Pehla build 10–30 min lag sakta hai (SDK, Gradle, pehla compile). Baad wali builds 2–5 min mein hoti hain.

**GitHub Actions:** `.github/workflows/build-android.yml` har push par APK banata hai.

1. Repo → **Settings → Secrets and variables → Actions** mein secrets daalein:
   - `UNITY_LICENSE` — license file ka poora text
   - `UNITY_EMAIL` — Unity account email
   - `UNITY_PASSWORD` — Unity account password
2. `main` par push karein → **Actions → Artifacts** se `RickshawFleetEmpire-APK` download karein.
3. Pehla run slow ho sakta hai ya fail bhi ho sakta hai — secrets check karke dobara chalayein.

## Missing cheezein — IMPORTANT

### 1. Hero auto rickshaw model MISSING hai

- Asset pack mein hero rickshaw ka 3D model nahi hai.
- Best match: **Sketchfab — "Autorikshaw - Indian Tuk Tuk" by bhagathartworks, CC-BY 4.0**
- Link: https://sketchfab.com/3d-models/autorikshaw-indian-tuk-tuk-5775d012693741008acff9dad410e92d
- Free Sketchfab account se **login karke download karein** (bina login 401 error). GLB/FBX le kar `Assets/3D_Models/Rickshaws/` mein rakhein.
- CC-BY 4.0: credits mein author ka naam dena zaroori hai.
- Tab tak placeholder (Kenney Car Kit gaari / simple box rickshaw) use karein.

### 2. Mixamo animations MISSING hain

- Driver / passenger walk, sit, wave animations nahi hain.
- Mixamo (Adobe) se free download karni hongi — Adobe account chahiye.
- Tab tak characters static rahenge — ye expected hai, bug nahi.

### 3. Aur chhoti gaps

- Alag money-stack aur crescent-moon models nahi hain.
- Alag market stall nahi hai (itch.io paid $3.99 — nahi liya, paid cheez nahi leni).
- Bus model nahi hai (Kenney Car Kit mein bus nahi).
- Full-length background music nahi — sirf 9 short tracks hain.

Poori list: asset pack ke `credits.txt` aur `01_3D_Models/Rickshaws/README_RICKSHAW_MISSING.txt` mein.

## Graphics — short mein

- **Screenshot 1 (Suzy's jaisi)** clean, bright graphics chahiye.
- **Screenshot 2 (dhaba wali)** dull, bhoori graphics NAHI chahiye.
- Poori comparison + hex codes: `GRAPHICS-GUIDE.md` dekhein.
- Jules prompt: `JULES.md` dekhein.

## Unity mein kholne ke baad (3 steps)

1. Unity 2022.3 LTS mein project kholo, URP package import hone do.
2. Menu se `RickshawFleet > Setup URP + Materials` chalao — URP asset, MSAA 4x, soft shadows aur 8 palette materials ban jayenge.
3. Menu se `RickshawFleet > Build Main Scene` chalao — poora scene (isometric camera, bright light, cream floor, 3 route zones, garage, rickshaw stand) ban jayega. Phir `RickshawFleet > Build Placeholder Rickshaw` se peela/hara placeholder rickshaw banao. Asli Sketchfab rickshaw aane par isko replace karna hai.

## Credits

- Kenney / KayKit: CC0. Quaternius: CC-BY. Sketchfab rickshaw: CC-BY 4.0.
- Fonts: Open Font License (Baloo 2, Fredoka, Poppins, Noto Sans Devanagari).
- Game code aur design: Digital Brand Hive — https://digitalbrandhive.com/

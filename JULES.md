# JULES.md — Google Jules ko dene wala exact prompt

> Neeche wala prompt jaisa ka jaisa Jules ko paste karein. Is file ka baaki hissa Jules ko mat dein.

---

## Prompt — start

Build a complete Unity 2022.3 LTS game, **Rickshaw Fleet Empire**, URP, Android, portrait 9:16.

**Concept — Option A: Arcade Idle Avatar.** Player ek auto rickshaw driver hai: passengers uthao, coins kamao, fleet badhao. Avatar dikhta hai aur chalta hai — button-only manager screen nahi.

**Loop:** driver stand par wait karta hai → passengers queue mein aate hain → pickup → route par drive → drop → visible coins + "+₹" popup → coins se upgrades.

**Routes (exactly 3, is order mein):** 1) Bada Bazaar Market (start, fare ₹20), 2) City University Campus (unlock, ₹35), 3) Metro International Airport (unlock, ₹60). Har route ka apna colour, icon aur landmarks hon.

**Graphics — VERY IMPORTANT:** Pehli screenshot (Suzy's jaisi) clean bright graphics — cream floor `#F5E6C8`, bright blue walls `#3B5BDB`, warm light, soft shadows, gol-mol chubby characters, saturated rang. Doosri screenshot (dhaba wali) dull bhoori graphics NAHI — no muddy brown ground, no foggy/dark look. Poori guide `GRAPHICS-GUIDE.md` mein hai — usko exactly follow karo. Rickshaw bada aur centre mein dikhe, chhota nahi. Body yellow `#FFC300`, canopy green `#2ECC71`.

**Camera:** isometric 45deg horizontal, 30deg downward tilt, portrait 9:16 safe area. URP soft shadows ON, MSAA 4x.

**Characters:** driver walk/sit/drive/wave karta hai; 12 named passengers `game_copy.txt` se. Quaternius characters use karo. Mixamo animations MISSING hain — simple procedural bobbing/walk-in-place use karo aur code mein `TODO: Mixamo animation` hooks chhodo. Animations hone ka jhootha claim mat karo.

**Hero rickshaw — MISSING, placeholder banao:** Model invent mat karo. Primitives se simple placeholder rickshaw banao (`Rickshaw_Placeholder` prefab, yellow/green), ek prefab + ek script reference taake swap aasan ho. Final model Sketchfab "Autorikshaw - Indian Tuk Tuk" by bhagathartworks (CC-BY 4.0) hoga — https://sketchfab.com/3d-models/autorikshaw-indian-tuk-tuk-5775d012693741008acff9dad410e92d — free login se download karke replace hoga.

**Economy (`game_copy.txt` ke exact numbers):** start ₹500; fares ₹20 / ₹35 / ₹60; 6 upgrades (Engine, Seats, Fuel, Horn/tips, Driver Skill, Fleet); events Rain 2.5x, Eid 3x; offline earnings max 2 hours; 3 rickshaw ke baad prestige/fleet expansion. Fares ya route names invent mat karo.

**UI:** coins counter (top), route picker, upgrade panel, Watch Ad button, event banner, passenger queue. MenuScene: logo, title background, Play, Settings (sound, Hinglish). Fonts: Baloo 2 headings, Poppins body, Fredoka numbers. Text Hinglish (Roman script).

**Ads — REAL IDs (2026-12-05):** App ID `ca-app-pub-8429524595311542~7743200479`, Banner `ca-app-pub-8429524595311542/1868232273`, Rewarded `ca-app-pub-8429524595311542/6160499375 (REAL)`, Interstitial `ca-app-pub-8429524595311542/6430118802`, App Open `(abhi nahi bana)`. Google Mobile Ads plugin `.unitypackage` se install karo. Banner neeche, Rewarded Watch Ad par, Interstitial har 5 rides ke baad. Ads fail hon to game crash na kare.

**APK build:** package `com.digitalbrandhive.rickshawfleetempire`, version `1.0.0`, portrait only, min API 24, target API 34. Build `.github/workflows/build-android.yml` (game-ci/unity-builder@v4, Unity 2022.3) se pass hona chahiye — iske liye Unity license + Android SDK chahiye, pehla run setup time lega.

**Deliver:** 1) working Unity project, Unity 2022.3 LTS mein no errors; 2) MainScene poora loop; 3) MenuScene; 4) `Rickshaw_Placeholder` prefab; 5) `TODO: Mixamo animation` hooks; 6) `BUILD-NOTES.md` — kya works, kya placeholder, kya missing (hero rickshaw, Mixamo animations). No paid assets, no real ad IDs, no invented files — missing ho to BUILD-NOTES mein likho, fake mat karo.

## Prompt — end

---

## Jules chalane se pehle checklist

- [ ] Repo mein README, GRAPHICS-GUIDE, JULES aur `Assets/Art/Materials/` hain.
- [ ] Asset pack ki files `Assets/` mein import hain.
- [ ] Jules ko sirf upar wala prompt dein.
- [ ] Kaam milne par pehle `BUILD-NOTES.md` padhein.

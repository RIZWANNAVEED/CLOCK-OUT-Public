# CLOCK OUT

**An offline survival horror game for Android by DEADBOLT**

## [Download v29 for Android](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/download/v29/CLOCK-OUT-Overtime-v29.apk)

Android 7.1 or newer · ARM64 · landscape · [Release notes and checksum](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/tag/v29)

Open the APK in **Downloads** and choose **Install** or **Update**. To keep progress, install over your existing copy. If Android reports a signing conflict, keep the existing installation until you have checked the certificate.

## Story

Ayaan Malik promised his family he would be home early. By the time he leaves his desk, the office is in lockdown. Getting home means slipping past infected colleagues, finding a way through the building with Sana Iqbal, and crossing a city in the rain.

![Ayaan and Sana in the conference room](Docs/References/RescueContinuity/Conference.png)

## Playing the game

Watch where the infected look and listen for their footsteps. Crouch behind furniture, create distractions and decide when to run. In the office, you can ask Sana to hide or wait while you move into position to operate two switches together. Later, the view shifts to the driver's seat and then behind Ayaan for the sprint home.

Choose **Easy**, **Medium** or **Hard** when starting a new story. Medium is the default. You can change difficulty from Pause when the current challenge allows it. Continue restores your checkpoint and difficulty. The campaign has 24 playable checkpoints and a separate completion record.

| Office escape | The road home | Inside the house |
| --- | --- | --- |
| ![Taking cover](Docs/References/RescueContinuity/Hidden.png) | ![Driving at night](Docs/References/Greenbelt_RoadCockpit.png) | ![The upstairs hallway](Docs/References/HouseWings/Upper.jpg) |

## Campaign

| Chapter | Title | Chapter | Title |
| --- | --- | --- | --- |
| 01 | Overtime | 06 | The Detour |
| 02 | Blind Spot | 07 | The Last Exit |
| 03 | Power Failure | 08 | The Road Home |
| 04 | The Rescue | 09 | The Run Home |
| 05 | The Lobby | 10 | The Broken Promise |

## What's new in v29

- Search the bag and scattered belongings for a wire and a security ID. The parking booth now fits Ayaan's height.
- The lift uses quieter mechanical sounds. The opening phone buzzes and lightning strikes are gone. Rain and intentional distractions remain.
- The workday poses, pursuit and bedroom entrance have been revised. The third solid obstacle impact ends a street run.

## Earlier house improvements

- The TV lounge connects two separate hallways. The left door leads to the drawing room and kitchen. The right door leads to the bathroom, guest bedroom and stairs.
- Room cameras stop at the walls. Each room has a return door, and the kitchen aisle is clear.
- The letter has no reading timer. Skip it immediately or read at your own pace. The ending song, *Sang Banay Jahan*, starts when you dismiss the letter.

**Android 1.0.29 · version code 29 · ARM64 · landscape**

This is a debug-signed test build. Physical device testing is pending. APKs are kept outside Git.

## Run in Unity

Install Git LFS and Unity **6000.3.29f1**. For Android builds, include Android Build Support, the SDK and NDK tools, and OpenJDK in Unity Hub.

~~~sh
git lfs install
git clone https://github.com/RIZWANNAVEED/CLOCK-OUT-Public.git
cd CLOCK-OUT-Public
git lfs pull
~~~

1. Add the cloned folder in Unity Hub and let Unity finish importing the project.
2. Open [OvertimePrototype.unity](Assets/Scenes/OvertimePrototype.unity) and press Play. The scene runs all ten chapters.
3. To check the house, run **CLOCK OUT → Check house coverage** and **CLOCK OUT → Check The Broken Promise** in separate fresh Play sessions.

## Project guide

- [Current status and team handoff](Docs/PROJECT_STATUS.md)
- [Game design](Docs/GAME_DESIGN.md) and [visual direction](Docs/VISUAL_DESIGN.md)
- [Difficulty and save compatibility](Docs/DIFFICULTY_SYSTEM.md)
- [Play Mode results](Docs/TEST_REPORT.md) and [known issues](Docs/KNOWN_ISSUES.md)
- [Chapter 10 route and ending cues](Docs/THE_BROKEN_PROMISE.md) (story spoilers)

## Credits

Developed by **Rizwan Naveed** · DEADBOLT

EC-334 Game Design & Development · Punjab University College of Information Technology

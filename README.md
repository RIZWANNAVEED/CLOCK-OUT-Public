# CLOCK OUT

**An offline survival horror game for Android by DEADBOLT**

## [Download v33 for Android](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/download/v33/CLOCK-OUT-Overtime-v33.apk)

Android 7.1 or newer · ARM64 · landscape · [Release notes and checksum](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/tag/v33)

Open the APK in **Downloads** and choose **Install** or **Update**. To keep progress, install over your existing copy. If Android reports a signing conflict, keep the existing installation until you have checked the certificate.

## Story

Ayaan Malik promised his family he would be home early. By the time he leaves his desk, the office is in lockdown. Getting home means slipping past infected colleagues, finding a way through the building with Sana Iqbal, and crossing a city in the rain.

![Ayaan and Sana in the conference room](Docs/References/RescueContinuity/Conference.png)

## Playing the game

Watch where the infected look and listen for their footsteps. Crouch behind furniture, create distractions and decide when to run. In the office, you can ask Sana to hide or wait while you move into position to operate two switches together. Later, the view shifts to the driver's seat and then behind Ayaan for the sprint home.

Choose **Easy**, **Medium** or **Hard** when starting a new story. Medium is the default. You can change difficulty from Pause when the current challenge allows it. Continue restores your checkpoint and difficulty. The campaign has 28 playable checkpoints and a separate completion record.

| Office escape | The road home | Inside the house |
| --- | --- | --- |
| ![Taking cover](Docs/References/RescueContinuity/Hidden.png) | ![Driving at night](Docs/References/Greenbelt_RoadCockpit.png) | ![The upstairs hallway](Docs/References/HouseWings/Upper.jpg) |

## Campaign

| Chapter | Title | Chapter | Title |
| --- | --- | --- | --- |
| 01 | Overtime | 07 | The Detour |
| 02 | Blind Spot | 08 | The Last Exit |
| 03 | Power Failure | 09 | The Road Home |
| 04 | No Way Down | 10 | The Run Home |
| 05 | The Rescue | 11 | The Broken Promise |
| 06 | The Lobby | | |

## What's new in v33

On Hard, restore power by solving two wire boards. The first has three pairs and the second has four. Retry changes both patterns. In Power Failure, tap the plain metal box under the supervisor’s papers and search the other desks for its key. [Office puzzle guide](Docs/SECURITY_DOORS.md)

## What's new in v32

The service gate now leads to [No Way Down](Docs/NO_WAY_DOWN.md). Watch the security monitors, time two announcements and cross a storm-battered skybridge alone. Players who have reached The Rescue or a later chapter can select **Blocked stairs** in Load Game. Continue keeps the previous destination.

Reopen the live cameras to track the guards, check your notes and time the cabinet crossing with the rain. Ayaan braces with both hands and walks through the service door into the workshop. This build also softens footsteps for Ayaan and the infected.

## What's new in v29

- Search the bag and scattered belongings for a wire and a security ID. The parking booth now fits Ayaan's height.
- The lift uses quieter mechanical sounds. The opening phone buzzes and lightning strikes are gone. Rain and intentional distractions remain.
- The workday poses, pursuit and bedroom entrance have been revised. The third solid obstacle impact ends a street run.

## Earlier house improvements

- The TV lounge connects two separate hallways. The left door leads to the drawing room and kitchen. The right door leads to the bathroom, guest bedroom and stairs.
- Room cameras stop at the walls. Each room has a return door, and the kitchen aisle is clear.
- The letter has no reading timer. Skip it immediately or read at your own pace. The ending song, *Sang Banay Jahan*, starts when you dismiss the letter.

**Android 1.0.33 · version code 33 · ARM64 · landscape**

This is a debug-signed test build. The developer tested v33 on a Pixel 7. APKs are kept outside Git.

## Run in Unity

Install Git LFS and Unity **6000.3.29f1**. For Android builds, include Android Build Support, the SDK and NDK tools, and OpenJDK in Unity Hub.

~~~sh
git lfs install
git clone https://github.com/RIZWANNAVEED/CLOCK-OUT-Public.git
cd CLOCK-OUT-Public
git lfs pull
~~~

1. Add the cloned folder in Unity Hub and let Unity finish importing the project.
2. Open [OvertimePrototype.unity](Assets/Scenes/OvertimePrototype.unity) and press Play. The scene runs all eleven chapters.
3. To check the house, run **CLOCK OUT → Check house coverage** and **CLOCK OUT → Check The Broken Promise** in separate fresh Play sessions.

## Project guide

- [Project status](Docs/PROJECT_STATUS.md)
- [Game design](Docs/GAME_DESIGN.md) and [visual direction](Docs/VISUAL_DESIGN.md)
- [Difficulty and save compatibility](Docs/DIFFICULTY_SYSTEM.md)
- [Play Mode results](Docs/TEST_REPORT.md) and [known issues](Docs/KNOWN_ISSUES.md)
- [Chapter 11 route and ending cues](Docs/THE_BROKEN_PROMISE.md) (story spoilers)

## Credits

Developed by **Rizwan Naveed** · DEADBOLT

EC-334 Game Design & Development · Punjab University College of Information Technology

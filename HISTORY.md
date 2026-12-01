# Repository History & Project Chronology

This document chronicles my journey with **Blockland**—from watching it on TV as a teenager in the mid-2000s, through the pre-retail mod pack era and the 2015–2016 golden age of my add-on work, all the way to the 2026 consolidation and modernization of **`Blockland-Mods`**.

---

## 1. The Alpha Era & Early Modding (2004–2006)

### Background: Half-Life 1 Modding (2002, Age 12)
Before I ever touched Blockland, I had already been modding **Half-Life 1** for a couple of years, starting back in 2002 when I was 12. That background in picking apart game files and scripts is what got me into Blockland's internals so quickly.

### Discovering Blockland Alpha (Late 2004 – February 2005, Age 15)
*Note: Blockland's initial alpha launched on November 15, 2004, and Kevin Pereira spotlighted it on G4's **The Screen Savers** on February 11, 2005—though in my memory it all blends together around late 2004.*

I saw Kevin Pereira demoing Blockland Alpha on *The Screen Savers*, and several of my school friends caught the same broadcast. That following weekend, one of them hosted a server for us.

My very first build was a skyscraper that the five of us constructed together—me and four of my IRL school friends: **Liquid Snake**, **ShadowLink**, **Nicholas D. Wolfwood**, and a fourth friend whose exact handle I forget (probably **Neo** or **Agent Smith**, since he was huge into *The Matrix*). Because there was no brick trust system yet, anyone could walk up and wreck what you built—so we literally took shifts guarding it from random players trying to tear it down. Back in those Vanilla days, I hadn't settled on **Fooly Cooly** as my handle yet either; I changed my username constantly, sometimes going by **Vash** or **Wolfwood** before my friend claimed the full *Trigun* name.

### First Mods & The Cloaking Cape (Early 2005, Age 15)
I kept playing online and offline over the following months. Eventually, my friend **Liquid Snake** joined my game and messaged me over AIM about how easy Blockland was to mod. People were actively trying to figure out how to restrict brick destruction, and there didn't seem to be any publicly released mods yet. Knowing I already had Half-Life 1 modding experience, he suggested I poke around in it.

That led to my first Blockland mod: **the Cloaking Cape**. Initially it was just a single-flag change in the cape's datablock entry (`isInvisible = 0` to `isInvisible = 1`, as far as I can recall). I started refining it so you would only cloak while standing still, and so you became completely invisible rather than semi-transparent. I was testing it publicly on my own server when, within a week, someone else beat me to releasing a similar mod—theirs turned you into a transparent yellow silhouette for some reason, and they got all the hype, so I never bothered releasing mine.

### Buggy Tweaks & "The Brick Alchemists" (Early–Mid 2005, Age 15)
From there, I kept learning more about the Torque Game Engine and tweaking things like the old buggy. Around this time, someone joined my server saying they had heard I was a modder—probably from **Liquid Snake** or our online friend **Predator**, who liked to server-hop back then.

I forget the kid's name, but *Fullmetal Alchemist* was huge at the time, and he already had a whole setup going, including a website with example building scripts. He wanted to form a clan of "scripters" who each specialized in a different style of auto-build script—something like **The Brick Alchemists** (the exact name escapes me now). I became the **bridge-building specialist**, since for whatever reason most people back then couldn't figure out how to reliably auto-build bridges. We grew to around 8–10 members before dissolving when the founder abruptly vanished. Because the community was scattered across multiple websites at the time, it's hard to be 100% certain, but I'm fairly sure we were the first—or one of the very first—Blockland clans.

### The Mod Pack Wars: AIO vs. TBM (Mid 2005, Age 15)
A few months later, Liquid Snake told me about two major mod packs that had just dropped: **TBM (The Better Mod)** and **AIO (All-In-One)**. After checking out TBM's website, I hopped around servers asking about them—I was hesitant to download a heavily modified version of Blockland out of concern for viruses or sketchy files.

I ended up choosing **AIO** over **TBM** due to allegations of malicious code in TBM. At the time, the developers of the two packs were feuding over implementation approaches, and the rumor was that TBM had added code specifically designed to detect and break AIO installations.

As it turned out, that claim was true—specifically if you installed the AIO and TBM base folders side-by-side inside the same Blockland Alpha directory. The TBM devs later apologized and stripped it out, though by then I had already dug into the code myself, found the offending check, removed it, and merged both mod packs together so I could join both AIO and TBM servers without any issues.

### The `decal.jpg` "Virus" Scare (2005–2006, Age 15–16)
Not long after came the infamous **Blockland decal virus**. If you joined an infected server, it downloaded a `decal.jpg` file into a hardcoded path in Blockland Alpha that overrode the `.ifl` image file list used for chest decal swapping. Fixing it was as simple as deleting `decal.jpg`—but because most of the playerbase back then consisted of non-tech-savvy kids, people panicked and had meltdowns thinking the family computer had been compromised.

### Attic Deathmatches, RTB & The Drive Crash (2005–2006, Age 15–16)
After the drama settled, I spent time making fun throwaway mods, building, and playing chaotic deathmatch servers. One map that really stuck with me was the **Attic** map in AIO, with its little hidden nooks, a table, and a big circular window.

Then **Return to Blockland (RTB)** dropped (the pre-retail `v1.045` mod pack). The AIO devs were burned out from the community drama and the hassle of keeping the pack updated—I remember chatting with one of them on his server once and getting a noncommittal "maybe" on whether AIO would continue. Even though RTB didn't have every single feature AIO did, the features it *did* have were much more refined.

The **Magic Wand** was the biggest game-changer: hitting a brick popped open a UI that let you scale its dimensions directly (and you could lag a server pretty badly with it). Then there were **moving platforms**—most people used them for basic elevators since straight vertical vectors were easiest to configure, but if you rotated them, you could send platforms gliding diagonally all over the map. I spent about a week decking out the **Vanilla Bedroom** with a TV in front of the window, an enterable GameCube you could open and close, and a giant slide setup behind the bed. Naturally, just like some of my Half-Life 1 mods, I lost all of it in a hard drive crash.

---

## 2. Retail Launch & BL_ID 219 (February 2007, Age 17)

Eventually I wound down on Blockland, only popping in occasionally to build and kill time while shifting my focus back to playing and modding **Sven-Coop**.

Then, on **February 24, 2007**, **Blockland Retail** dropped. Liquid Snake called me the day of release saying something along the lines of: *"Dude, Badspot finished Blockland and released it! There's a Blockland ID system—you gotta buy it now to get a low number! It doesn't have as much as the mod packs yet, but people are discussing mods on the forums. You gotta get it and start making some!"*

It took me until the next day (**February 25, 2007**) to convince my dad to let me use his PayPal account to buy a key, and I ended up with **BL_ID 219**—which is also when I finally settled on **Fooly Cooly** as my consistent username.

---

## 3. Early Retail, IGSO & The Birth of FFC (Spring–Summer 2007, Age 17)

### First Dedicated Server & Meeting Lalam (Late February – March 2007)
Shortly after buying Blockland Retail, I had my dad set up the port forwarding so I could host a dedicated server. Back then, my in-game avatar was a Navy Seal—inspired by how much *Counter-Strike* I was playing at the time. My first retail freebuild was on **Slate**: I started with a small town and a river, someone joined and built a waterfall, I added a small mansion with hidden rooms, someone else built a little houseboat, and then I set to work building a replica of the **Tendo house from *Ranma 1/2***.

While I was working on the Tendo house, I met **Lalam**, who built a pyramid with an upside-down pyramid balanced on top of it. I've stayed in touch with him to this day. He became the first of many players I affectionately thought of as a sidekick—a regular wingman who would always hop into my server to build, hang out, and follow whatever I was modding.

### Meeting Jookia & The Overnight Birth of IGSO (Spring 2007)
Liquid Snake and Predator would still drop into my server to check in and chat. During one of those sessions, I was explaining to Liquid my idea for a mod that would make it easy to control and tweak server preferences through a custom UI—something I planned to call **IGSO (In-Game Server Options)**.

Right in the middle of me describing how I was going to lay out the UI, another player in the server—**Jookia**—chimed in. He hadn't said a word up to that point, so I had just assumed he was a regular player passing through. Without any introduction, he said something along the lines of: *"That's a great idea, let's collaborate on it. You do the UI and I'll do the back-end stuff. I'm going to stop playing to go work on it right now and I'll join back later. Bye."*—and immediately disconnected.

I was pretty flabbergasted by the audacity of a complete stranger trying to take over my idea on the spot. I told Liquid I was hopping off to build it myself right then and there so he wouldn't beat me to it. I left my server, pulled an all-nighter to get the core functionality working, posted it to the Blockland Forums, and crashed on my bed right next to my PC desk.

I woke up the next day to people absolutely loving **IGSO**, along with a flood of requests for new features and additional server options. That original UI was short and wide: a column of buttons on the left, a player list in the center, a column of buttons on the right, and a dropdown menu with an input field underneath the player list for selecting and changing preferences.

Shortly after releasing IGSO, I met another regular "sidekick," **Bloopy**. He and Lalam were playing on my server constantly around this time—meanwhile, **Predator** had completely disappeared from the scene by then.

### Redesign, Another Drive Crash & The Inception of FFC (Spring–Summer 2007)
Over the next month or so, I kept adding features, refining the code, and even redesigned the UI to look more like the default admin menu—though people never seemed as fond of that layout as the original. I was actually in the middle of porting the new features back to the old UI when **another hard drive crash** wiped out the original IGSO source code (leaving only older copies floating around in the community) along with my first Slate freebuild.

Frustrated over losing my work and needing a break, I hopped into a server Liquid Snake had started hosting. When I joined, Liquid was chatting about mod ideas with the creator of **PTTA (Power to the Admin)**—an admin mod from the vanilla RTB days that had a bad reputation because admins used it to troll and abuse players (tumbling them, blinding them, teleporting them all over the map). The creator was complaining about having his mod removed from the forums—presumably for being too abusive to players, though only Badspot knew the exact reason—while awkwardly oversharing about his personal life and an upcoming date.

As awkward as that conversation was, the big takeaway for me was the inception of **FFC (Fooly's Fun Commands)**. Instead of building tools to abuse players, I decided to create a suite of commands focused on fun for everyone on the server—while keeping any "abusive" or troll commands strictly as private mods on my own server just for laughs.

### Hanging Out with Badspot & Rotondo (AoT & The Blockland Demo Video)
Before I even released FFC, I had an open line of communication with **Badspot**, and he didn't mind me hanging around when he and **Rotondo** were testing things. He even put me in one of Blockland's official demo videos around this time, wearing that same Navy Seal avatar. I had randomly joined his server and ended up in an arena death-pit minigame he had set up where everyone was armed with spears and fighting to be the last one standing (touch the ground or die, and you were out).

The most time I ever spent chatting with him, though, was during the early days of **Age of Time (AoT)**, Badspot's attempt at an MMORPG. Late one night after most of the other players had logged off, it was just Badspot, Rotondo, and me. The two of them were talking through ways to improve one of their systems and venting about some of the AoT and Blockland playerbase. I chimed in with some insight—and casually mentioned how I had taken Alpha AoT and easily updated it to run on the modern release just as a test. Badspot told me not to release that or he'd ban me.

---

## 4. Building FFC, Meeting Aloshi & Custom Hats (2007–2008, Age 17–18)

### The First FFC Release & The Horse Datablock Workaround (Mid–Late 2007, Age 17–18)
To kick off **FFC**, I decided to port some of the old player transformations from **AIO** over to Retail—specifically the **Lego Monkey** and **Skeleton**—and modeled the original **Blockland Dog** myself using **MilkShape 3D** (which I already knew from making simple Half-Life 1 models).

Getting those working in Retail was tricky because back then I had no way to convert `.dts` models back into `.ms3d` or `.obj` to inspect the skeleton and mount points directly. Instead, I used a workaround: I took Retail's default **Horse** datablock, hid the horse's body node, scaled the Monkey and Dog to match the horse's proportions, and mounted the custom model as an image on the horse. That made all of the horse's animations and mount points work seamlessly with the custom models. I also added hardcoded color options (Red, Blue, Green, Yellow, Purple, etc.).

At that point, I did the first public release of **FFC**—though I let **Liquid Snake** post it on the Blockland Forums on my behalf. He... didn't do the greatest job with the presentation. It was super bare-bones: just a title, a short explanation, and a plain list of commands.

### Meeting Aloshi, Node Helpers & `/mountme` (Mid–Late 2007, Age 17–18)
I kept pushing forward on new features, and one night while server hopping I ran into **Aloshi** (yes, the future creator of *EmulationStation*—he was making Blockland mods back then). At the time, he was working on his **Parachute** mod with a self-admitted rough little backpack model, experimenting with helper functions to hide the default Blockland player's nodes while mounting and swapping between the stowed and deployed backpacks. He was stuck trying to figure out why his function was causing the entire player model to reveal every single node colored solid black whenever the parachute was used.

We chatted about coding for a while, and after I mentioned FFC, I asked if I could take a look at his node-management code. I barely understood that side of Torque at the time, so having real code to study was huge. I cleaned up his helper functions, organized everything properly, and wrote comments documenting what each part did.

That streamlined node code did wonders for FFC. It also got me wondering what kinds of objects you could attach to a player's mount points—which led me to beta-test `/mountme part` on my own server by mounting myself onto the heads of players who were just minding their own business building, suddenly chiming in with *"Hey... what ya building? Looks interesting."*

### Custom Hats & Majora's Mask
With node management and mounting figured out, I refined FFC's transformation code and moved on to the next obvious step: **hats**. I modeled every custom hat in FFC myself—with the exception of **Majora's Mask**, which was a free *Ocarina of Time* rip someone had posted online that I flat-shaded and ported to `.dts`.

Eventually I hopped back into Aloshi's server to offer him the cleaned-up node code for his parachute, though by that point he had already figured it out on his own.

### The First Run-In with Trader (Pre-JVS, Age 17–18)
Around this time—after meeting Aloshi and before **JVS** was released—someone told me **Trader** had an issue with me, so I joined his server to see what was up. He was busy testing doors and elevators, which happened to be something I was also experimenting with at the time out of appreciation for the old moving platforms in vanilla RTB. Retail had physics quirks that vanilla didn't: players would clip right through moving static meshes, and you couldn't shift bricks around after placing them like you could in vanilla.

I didn't go in looking for a fight; I just quietly watched him test his elevators and doors until he noticed me and started talking. He opened with something along the lines of: *"You know Fooly, FFC is trash and poorly made. I hate how popular you are for such a crappy mod when I'm over here working on making high-quality mods."*

I told him I just made what I thought people would find fun and that it wasn't that serious, and asked if that was really his issue with me—just that I was more popular. He went quiet, so I pivoted to the tech side: *"So how goes the elevators? I was working on something similar—did you figure out a way to fix the mesh clipping while moving?"* He said he hadn't yet, and was thinking about mounting players to it like a vehicle or something. I flew around his server for a bit after that, and next thing I knew, I was kicked and banned from his server.

---

## 5. The `Computer` Freebuild, SlickSilver555 & Multi-Tool (2008–2010, Age 18–20)

### Slopes, `Item_RC`, Private Admin Punishments & Porting `Computer`
While refining FFC, I kept hosting my freebuild server. Around this time, I was running the **Slopes** map, where someone built three ski courses and I built a big ski lodge with a semi-functional police SUV parked out front. I also implemented a few of the old PTTA functions (`/slap`, `/tumble`, `/blind`), plus a new PTTA-style `/swap` command that let you swap bodies with other players. All of those PTTA-style commands were restricted to Super Admin or Host only and kept strictly for private use on my own server—handy for messing with players who joined just to ragebait and start trouble.

It was also mainly during the **Slopes** era that I developed **`Item_RC`**, a remote-control item for vehicles. Pointing at a vehicle and clicking attached your player camera to it, which automatically gave you control of the vehicle. I built in a limited operating range from your character's body, a simple right-click to exit remote control, a package guard to stop other players from jumping into the seat and taking over, and a default guard preventing multiple RC controllers from hijacking vehicles from one another (with a toggleable option if you wanted to allow RC stealing). As for the controller model itself, I believe I got it from **Aloshi** or one of his mods, though I'm not completely sure who originally made it.

Fortunately, I pushed out a major FFC update right before **yet another hard drive crash** hit. I lost the Slopes save in the crash (though I managed to get a copy back from a friend later). Once I got my PC back up and running, I moved my freebuild over to **Computer**—an old AIO map I ported to Retail. I had actually met its original creator back in the pre-retail days before he vanished from the community; Liquid Snake and I used to mess around on that map in Alpha hunting for its secrets and checking out the low-poly motherboard, CPU, GPU, and PSU.

### Lalam's Link Figurines, ShadowLink & Slowing Down
Around this point, **Lalam** and **Bloopy** stopped playing as much and faded out of the scene. Lalam did reach back out later on to tell me he was hand-sculpting posable *Ocarina of Time* Link figurines out of modeling clay—and had even gotten offers from companies interested in his prototypes.

Meanwhile, **ShadowLink** would regularly pop into my server—usually when I wasn't around—just to check out the builds and leave his calling card: an orange-outlined pixel-art Triforce with printed bricks that simply said *"Hi Fooly"*, especially during the `Computer` map era.

I slowed down on public releases for a stretch, focusing on personal server mods and cleaning up my coding style for readability and efficiency. Liquid Snake and ShadowLink would drop in to build with me, and even a mutual IRL friend we called **Mascot** (both online and IRL) hopped on to build once—the only time I ever saw him build, putting together a basic castle roughly the size of the Saloon Liquid and I had built. I also built a semi-functional brick Tank around this time.

Around this period—after FFC and before Multi-Tool—I also retired the Navy Seal look and switched to my signature **Hobo** avatar: a grey beanie, blue hoodie, grey pants, one brown glove, one brown shoe, and an unshaven face decal. The design was inspired by a "what if" idea of what **Naota from *FLCL*** might look like as an adult who had fallen into depression—and it's actually the exact look my current GitHub avatar is based on.

### Meeting SlickSilver555 & The Birth of Multi-Tool
One day, while I was working on my semi-infamous *One Piece* **Going Merry** ship build in the corner of the `Computer` map, my next "sidekick" joined the server: **SlickSilver555**. He was only 12 or 13 years old, completely new to programming, and eager to learn how to make mods.

After making sure he actually had the attention span to listen, I walked him through the basics—variables, strings, and functions—pointed him to the Torque Game Engine documentation, and told him to grab a simple mod, poke at its code, and learn what things did through trial and error. When he logged off, I honestly didn't expect him to stick with it. I knew I was a bit of an oddball for learning PAWN to mod Half-Life 1 at 12, and online everyone felt ageless anyway (I had no idea how old Jookia or any of the other major modders were).

To my surprise, Slick took the advice to heart. He started coming back to my server constantly to ask how specific things worked and began writing his own mods. We used to bicker playfully about whether I counted as his teacher—*"You didn't teach me, I taught myself!"* I always gave him full credit for everything he figured out on his own after that first talk, while reminding him I still laid his foundations. Looking back, I think he just wanted to be able to say he was completely self-taught like me and some of the other modders he looked up to—especially after I had told him how I started at 12. Around 2024, he actually messaged me on Steam to say he appreciated everything I taught him; while he still considers himself mostly self-taught, he finally acknowledged that I helped lay his foundations and that his life would have gone on a completely different trajectory without me. (As an aside, I genuinely appreciate the online friends I grew up with—I still keep in touch with most of them today.)

During that same stretch of building and hanging out with Slick, I kept running into how tedious it was not having unified building utilities in Retail. Imagining a single tool—much like RTB's old Magic Wand—that could handle multiple building functions in one place sparked the inception of my **Multi-Tool** mod (`Tool_Multitool`).

---

## 6. Blockland v9, Bedroom Pixel Art, Multi-Tool & Luigi's Mansion (2008–2009, Age 18–19)

### The v9 Events Update & Moving to Bedroom (August 2008)
Around this time, Badspot released **Blockland v9** (August 8, 2008), introducing the built-in **Wrench brick events** system to replace the earlier community events mod. Initially I steered clear of it because both the community events mod and the official v9 events update had serious security issues, with people finding all kinds of exploits. That update also broke compatibility across a huge swath of existing add-ons, forcing most modders to rewrite and patch their work just to keep things running.

As I continued developing **Multi-Tool**, I started doing pixel art on the `Computer` map—but the map was getting crowded. I switched my server over to Retail **Bedroom**, and that era is when I met most of my long-term online friends—**Robo Noob**, **Jeff Plox (later Ausdon)**, **Zaeris (Narco)**, **Zio Zihk**, and **Death**—in that exact order.

### Multi-Tool Release & The Slick vs. Robo Feud
**Robo Noob** started out as an annoying kid who hung around my server chatting and testing whatever mods I was working on. He and **SlickSilver555** *hated* each other at first—constantly getting into heated arguments over things I can't even remember anymore—all while I just quietly kept building out the different modes of **Multi-Tool** in the background.

Having that existing line of communication with **Badspot** also came in handy while I was working on **Multi-Tool**: I couldn't figure out how the default Printer tool worked under the hood—it used a raycast instead of a projectile, and its source code was compiled and encrypted in `.dso` format. I shot Badspot an email asking for an explanation of how it worked, and he simply replied back with the Printer tool's actual source code.

When I finally finished the foundation of **Multi-Tool** and released it on the Blockland Forums, it didn't make huge waves at first. **The Duplicator** (by Randy and Ephialtes) had come out around the same time in 2008 and was soaking up all the hype. Players did gradually pick up Multi-Tool over time, though it also frequently got confused with another modder's multi-function wand that added similar—but far less optimized—modes. Theirs would lag the life out of a server just running a paint-fill, whereas I had already solved those performance bottlenecks in mine.

### Bedroom Pixel Art & Naming "Jeff Plox"
After releasing Multi-Tool, I hosted a **pixel art freebuild** on Bedroom for a while. It sparked plenty of debates over whether pixel art took real skill when automated tools existed to convert images into `1x1` brick commands. My stance was always that both had their place, but building by hand was great practice and showed genuine skill in color theory and feature interpretation—manually fixing the details that looked awful when an image was downscaled. That server is actually what kicked off my own hobby of making pixel art.

It was also during the Bedroom pixel art days that I gave **Jeff** his handle. I forget what his original username was, but he complained about not having a good name and asked if I would *please* help him brainstorm one. I asked what he liked, and he said Jeff Dunham—so I suggested **`Jeff Plox`** (with "Plox" purely as a corruption of "please"). He stuck with it for years before eventually renaming himself **`Ausdon`**, a play on his real name.

### *Luigi's Mansion* on Slate, Reconciling Slick & Robo, and 4-Player Pong (October 2008)
A bit later—around **October 2008**—I hopped into a *Garry's Mod* zombies match with Liquid Snake, had a blast, and then joined a Blockland server featuring a haunted mansion build. That put me in the mood to emulate and replay ***Luigi's Mansion***, which gave me the idea: *"What if I build a replica Luigi's Mansion like I did with the Ranma 1/2 house?"* I switched my server back to **Slate** and set to work.

During the Luigi's Mansion build, I finally got **Slick** and **Robo** to squash their beef—mostly by threatening to strip both of their admin rights if they couldn't get their act together. They actually ended up becoming best friends. We also had an ongoing inside joke that I was going to track Robo down, steal all his food, and lock him in the fridge—which came from how I used to mess with troublemakers by grabbing their IP from the console, running a reverse lookup, and casually dropping their city and state in chat.

Eventually Slick and Robo stopped hanging around the server as much, leaving mostly Jeff and me. Around then, **Zaeris** started spending more time on the server while **Zio** and **Death** popped in occasionally. Zaeris showed some interest in learning to mod, though he wasn't as hooked on it as Slick had been after I walked him through the basics; still, under his alternate handle **Narco**, Zaeris went on to release the **Rainbow Admin Orb** that I later salvaged into `FFC_AdminOrb`.

Meanwhile, players kept dropping in to build all kinds of things on Slate. I cleared out low-effort spam to keep the brick count healthy while preserving the good builds—and even put together a **four-player Pong** minigame using the new brick events system.

### MegaScience, Crono & The Stolen Camera Events Idea
Because of everything I had already figured out about Blockland's `Camera` mechanics back while building `Item_RC`, I had another idea brewing. Around this time on the *Luigi's Mansion* Slate server, **MegaScience** and **Crono** started hanging out regularly. MegaScience was busy testing a chatbot he had been working on for a long time, while Crono mostly wanted to chat about scripting and build in peace. He built a small Villa next to my Luigi's Mansion, and I copied my brick Tank over from the `Computer` save next to his Villa—which he upgraded with a small viewport and a functioning hatch and cannon.

During our scripting chats, I told Crono about an idea I had for **camera events**—where triggering `onActivate` or `onTouch` on a brick would automatically move your camera to a named target brick. Crono told me it was a great idea and that I should work on it.

Within a week, Crono went ahead, coded the idea himself, and released it on the Blockland Forums with zero credit to me—and to make it even more annoying, those camera events ended up being the exact mod that made his name as a modder. After that, I made it clear he wasn't really welcome on my server anymore. Kicking or banning him wasn't my style, so when he joined acting like nothing had happened, I simply ignored him. Eventually he asked if it was about the camera events, and I told him straight up: yes—he took my idea and didn't bother giving credit. His excuse was, *"Well, I thought you were gonna release it soon, and when you didn't in the past few days I decided to make and release it."* I told him that was a pretty weak excuse since he had no way of knowing whether I was working on it or not. After that he left and rarely came back, only popping in occasionally to look around before leaving without a word.

### Ephialtes, the IGSO `eval` Exploit & MoeCheese (Late 2008)
Right around this point—shortly before Retail **RTB** launched—**Ephialtes** joined my server for the very first time. (Unrelatedly, **MoeCheese** also popped in on a busy day not long after Ephialtes's visit, just to see what all the fuss about me was.)

Ephialtes's visit was pretty clearly a scoping-out mission. He flew around silently for a while testing out the different mods I had running, then finally spoke up: *"I don't get it. Why do people like you so much?"* When I told him I just hosted a fun freebuild and made mods, he called **IGSO** trash and asked why anyone would use it. I pointed out there wasn't really another server management add-on out there yet—and he replied, *"Not for long, we're about ready to release RTB."*

I tried to be friendly and said, *"Oh cool, I had heard you were working on bringing it back. Are you bringing back any of the old features?"* He completely ignored my question and shot back, *"It's going to do everything your crappy mod does, but better. You also have a security issue in IGSO."* When I asked what it was, he said it was how I handled `eval` for changing preferences—then refused to give any specifics, laughed, called me a *"shit coder"*, and left. A day or two later, he started spreading around how to exploit IGSO servers to grant yourself Super Admin, and I quickly pushed a patch to close the hole.

### Post-RTB2 Mod Audits, The "Dethrone" Thread & The Auto-Ban Trap (Late 2008 – Early 2009)
After the IGSO exploit and Retail RTB's release, I sat down for a full audit of all my mods—improving performance, cleaning up code legibility, and mapping out new features. I never ended up finishing the big feature overhauls for FFC and IGSO since I was finding myself having to reimplement a lot of what RTB already offered, though I still pushed out solid improvement updates for both. For **FFC**, I optimized its datablocks and finally ditched the hardcoded transformation colors—letting you simply pick a color with your spray can, transform, and take on that color.

Updating my mods anyway seemed to really irritate **Ephialtes**, **Trader**, and **Jookia**, who had apparently been banking on pushing me out of the scene by outdoing IGSO and FFC. **SlickSilver555** tipped me off to a thread on the RTB forums where the three of them and a few others were literally brainstorming ways to "dethrone" IGSO and FFC—discussing ways to sabotage my mods, incentivize people to use RTB over IGSO for server administration, and spread rumors to ruin my reputation. Fortunately, several of my server admins—including **Slick** and **Robo Noob**—were much more active on the Blockland Forums than I was and regularly defended me, calling out Ephialtes and Trader for lying and hating on me for no real reason. (And for the record, I haven't forgotten the rest of my admins if I haven't named them here—most of them were simply there to hang out, have fun, and chat, without trying to be a "sidekick" or anything, just enjoying the freebuilds and good times on the server.) All the while, I just kept my head down working on mods and getting spammed with requests for an FFC Cat to go with the Dog.

Around this same time, a server-crash exploit involving brick events made the rounds. I heard about it, dug in, figured out how it worked, and silently patched it on my own server—without telling anyone—adding an automatic permanent ban for anyone who tried to trigger it. Not long after, some random player joined, hung around for a bit, and suddenly said, *"You know, I could destroy your server right now if I wanted to."* When I told him he couldn't, he bragged that he knew something I didn't—claiming he had gotten a server-crash method from either Trader or Jookia (obviously I can't confirm that part). I just told him, *"The funny thing is, I know what you think I don't know, and if you try it, you'll end up banning yourself."* He scoffed, *"Yeah, sure,"* so I told him to go ahead and try it. He ran the exploit and immediately perma-banned himself on the spot.

Ultimately, the "dethrone" attempts didn't amount to much, though I stopped holding back about how I felt—openly telling anyone on my server who praised Ephialtes, Trader, or Jookia that they might make quality mods, but they weren't good people, and explaining what they had been doing. Plenty of skeptical players went to test the waters on their servers, mentioned my name or tried chatting with them, and came right back surprised at how fast they were talked down to or kicked. I told everyone they were always welcome on my server as long as they didn't cause trouble, which kept my server consistently one of the most active around.

Still, I started leaning more heavily into just building—swapping between *Luigi's Mansion* and the Bedroom pixel art saves. Then one day, after getting hit with yet another wave of FFC feature demands, I just stopped and thought to myself: *"What am I doing? Why do I even care about what any of these people want? It's just constant demands at this point, and I barely see any of my regular online friends anymore."* So I simply vanished from Blockland—shut down the server and ignored messages from people asking where I went.

---

## 7. Stepping Back, IRL Work & Offline Modding (Mid 2009 – Mid 2011, Age 19–21)

After walking away, I fell into a rough depression and stayed mostly bedridden for a couple of months—until **Liquid Snake** pulled me out of the rut by insisting we go get a job together because, as he put it, *"I'm too chicken to go in for an interview by myself."*

Suddenly all that online pressure and stress vanished, and I had a new direction: getting out into the world and learning real-life lessons. With almost nobody I knew working there, I treated those working years from mid-2009 to mid-2011 as an experiment in reinventing myself. I still tinkered with and refined some of my Blockland mods privately during that stretch, but I didn't host a dedicated server or release anything publicly.

---

## 8. Console Modding, Reconnecting Offline & The 2016 GitHub Return (2010–2016, Age 20–26)

### IRL Shifts, Gaming & Hardware Projects (2010–2015)
In **2010**, **Liquid Snake** and **Nicholas D. Wolfwood** moved out of state together to try living on their own. That turned into interpersonal drama between the two of them, ending with Liquid Snake cutting off his friendship with Nicholas—and unfairly cutting off me, **ShadowLink**, and a mutual IRL friend (who was part of the group even though he never played Blockland) too, simply assuming we were taking sides because we didn't reply to a Facebook message fast enough for his liking.

From **2011 to 2015**, I threw myself into learning new technical skills and hardware projects, while reconnecting and hanging out IRL with **ShadowLink** and that mutual friend after years of no contact. **Nicholas** would also come over after work sometimes to binge-play games, since I had built a PC strong enough to run *Fallout: Tale of Two Wastelands* and emulators, plus a 3DS for *The Legend of Zelda: A Link Between Worlds* (2013).

On the tech side, I got back into console modding and repair—something I had first dabbled in during high school—diving into **PS3** and **Xbox 360** modding. I also built a compact **mini-ITX home theater PC**, which I ended up using for a while to quietly tinker on my Blockland mods in private.

By **late 2015**, the modding itch came back: I had left my favorite mod (**FFC**) unfinished, so I kept working on it privately on that machine—and even chipped away at my *Luigi's Mansion* build just for fun. I considered releasing the updated FFC back then, but held off because it wasn't quite ready yet and I still needed to figure out where to host the minifig files for the minifig implementation.

### Early 2016: Maxwell's Reunion & Moving to GitHub
Then, around **early 2016**, **Maxwell** reached out to me because of an *"Old Blocklanders Reunion"* he was putting together. We caught up for a while, and he suggested I upload my old Blockland mods to **GitHub** so they could serve as a public portfolio showing what I could build for coding jobs.

---

## 9. Origins & The Golden Era (2015–2016, Age 26)

Taking that portfolio idea to heart, I dusted off my private Blockland codebase and began organizing it properly for public release on GitHub—at a time when the mid-2010s Blockland add-on community was still actively experimenting.

### June 4, 2016: The Initial Monolith
On June 4, 2016, I created this repository under the name `Blockland`. It originally housed three of my main projects together:
* **`Script_FFC` (Fooly's Fun Commands)**: A monolithic suite bundling custom player transformations (`/dogMe`, `/monkeyMe`), wearable heads (`/majoraMe`, `/shellMe`), admin camera effects, and avatar styling commands.
* **`Script_IGO` / `Script_IGSO` (In-Game Server Operations)**: An advanced in-game administration, chat hook, and script evaluation suite (`chat_scriptdump`, `chat_exec`).
* **`Tool_Multitool`**: A Swiss-army knife building and admin tool combining duplicators, measurers, brick erasers, and paint utilities.

---

## 10. The Great Fragmentation (Summer 2016, Age 26)

As individual add-ons grew in complexity, keeping multiple large projects inside a single repository became awkward for distributing on the Blockland Forums and RTB/Glass archive systems:

* **June 5, 2016**: Extracted `Script_IGO` into its own dedicated repository.
* **August 20, 2016**: Migrated `Script_FFC` out to `Fooly-Cooly/Script_FFC`.
* **August 21, 2016**: Moved `Event_setPlayerTransform`, `Item_RC`, and `Tool_Multitool` into standalone repositories.

By late August 2016, the tracked file tree of the original repository was cleared as each tool became independent. I repurposed the repo to host `IGSO` development before it went dormant as my focus shifted to other things.

---

## 11. The Modernization Renaissance (November 2026, Age 37)

A decade after writing that code, I decided to bring all of my Blockland modifications back home under one roof—establishing **`Blockland-Mods`** as a permanent, curated, open-source archive.

### Architectural Milestones in the 2026 Overhaul

#### 1. System_FFC: Monolith to Modular Ecosystem
* **Core Decomposition**: Broke down the legacy `Script_FFC` monolith into a lightweight, asset-free core framework (`System_FFC`) paired with independent content plugins (`FFC_AdminOrb`, `FFC_Hats`, `FFC_PlayerForms`).
* **Third-Party Registration APIs**: Centralized `/orb`, `/head`, `/form`, and `/normalMe` in core so other developers can register custom assets without depending on first-party art packs.
* **The Camera Culling Discovery**: Tracked down the Torque Game Engine quirk where `Camera` objects cull 3D DTS meshes in third-person view due to null `mShapeInstance` pointers, refocusing the Admin Orb system strictly on particle emitter dynamics.
* **Asset Salvaging**: Salvaged dynamic rainbow particle emitters from the legacy `Script_NewOrbRE` into `FFC_AdminOrb`.

#### 2. StaticMap_Bedroom_Vanilla: Reviving Alpha Heritage
* **From 2004 DIF to Modern DTS**: Resurrected Eric Hartman's authentic December 22, 2004 Darkstar Interior (`.dif`) of the classic Bedroom and ported it to modern Blockland v21+ via Blender 4.2 LTS and `io_scene_dts`.
* **The Contoured Collision Rollback**: An early pass tried to silence the engine's `> 256 collision vert/faces/edges` warning by replacing room collision with coarse axis-aligned boxes. That ruined navigation around bed posts and desk cutouts, so I rolled it back to accurate, contoured collision hulls with planar face dissolution (`bmesh.ops.dissolve_limit`).
* **System_StaticMaps Integration**: Implemented native compatibility with Wrapperup's `System_StaticMaps` (`map.cs`, `pref.txt`), while keeping standalone fallback hooks for servers without SSM installed.

#### 3. Event_setPlayerTransform: True Compass Alignment
* **In-Engine Rotation Audit**: Audited retail Blockland spawn vectors to fix an old yaw inversion bug, aligning East (`+1.570796` rad) and West (`-1.570796` rad) to ground-truth engine coordinates.
* **Brick Plate Math**: Replaced arbitrary offsets with exact vertical calculations based on retail brick plate units (`0.1 * brickSizeZ`).

#### 4. Repository Scaffolding & Provenance Restoration
* **Authentic 2016 Provenance**: Sanitized the author and committer identities across all 10 historical commits to `Fooly-Cooly <15135260+Fooly-Cooly@users.noreply.github.com>`, keeping the repository's 2016 origins intact on GitHub.
* **Branch Transition**: Retired the legacy `master` branch in favor of `main`.
* **Licensing Compliance**: Formally licensed the entire collection under the **GNU General Public License v3.0 (GPLv3)**, honoring Eric Hartman's foundational principle that Blockland community mods remain free and open-source.
* **Two-Tier Hygiene**: Enforced clean separation between public git tracking (`.gitignore`) and local development workspaces (`.git/info/exclude`).

---

## 12. Chronological Timeline

```
2002        (Age 12)      • Started modding Half-Life 1.
2004-11-15  (Age 15)      • Blockland Alpha (v0002) launches.
2004-12-22  (Age 15)      • Eric Hartman builds the original bedroomVanilla.dif interior.
2005-02-11  (Age 15)      • Kevin Pereira demos Blockland Alpha on The Screen Savers.
2005        (Age 15–16)   • First server with school friends; 5-person skyscraper with guard shifts.
                          • Liquid Snake introduces me to Blockland modding over AIM.
                          • Built my first Blockland mod: the Cloaking Cape (isInvisible = 1).
                          • Buggy tweaks; joined The Brick Alchemists (?) as bridge-building specialist.
                          • AIO vs. TBM feud; stripped TBM's anti-AIO code and merged both packs.
2005–2006   (Age 15–17)   • The decal.jpg / .ifl "decal virus" panic; AIO Attic map deathmatches.
                          • RTB (v1.045) drops; decked out Vanilla Bedroom (TV, GameCube, slide) before a drive crash wiped it.
2007-02-24  (Age 17)      • Blockland Retail releases; Liquid Snake calls about the new BL_ID system.
2007-02-25  (Age 17)      • Bought Retail via Dad's PayPal and registered BL_ID 219.
2007        (Age 17)      • Hosted first Retail dedicated server on Slate; met Lalam while building the Tendo house.
                          • Met Jookia; pulled an all-nighter to build and release IGSO (In-Game Server Options).
                          • Met Bloopy shortly after IGSO's release; Predator disappeared from the scene.
                          • Hard drive crash wiped original IGSO source and first Slate freebuild.
                          • Conceived FFC (Fooly's Fun Commands) after a chat on Liquid's server with the PTTA creator.
                          • Appeared in a Blockland spear death-pit demo video; late-night AoT chats with Badspot & Rotondo.
                          • First FFC release (via Liquid Snake) with Horse-mounted Monkey, Skeleton, and MS3D Dog.
2007–2008   (Age 17–18)   • Met Aloshi (parachute mod); refined his node-helper functions for FFC.
                          • Beta-tested /mountme part; modeled custom FFC hats and ported Majora's Mask.
                          • Run-in with Trader on his server (pre-JVS) over FFC's popularity vs. his doors/elevators; kicked and banned.
2008–2010   (Age 18–20)   • Hosted Slopes freebuild; developed Item_RC; major FFC update before another HDD crash.
                          • Ported AIO's Computer map; ShadowLink's Triforce calling cards; Going Merry build.
                          • Mentored SlickSilver555 on TorqueScript basics; conceived Tool_Multitool.
2008-08-08  (Age 18)      • Blockland v9 (Wrench brick events) releases, breaking older mod compatibility.
2008–2009   (Age 18–19)   • Moved to Bedroom; met Robo Noob, Jeff Plox (Ausdon), Zaeris (Narco), Zio Zihk, and Death.
                          • Released Tool_Multitool; hosted Bedroom pixel art freebuild; named Jeff Plox.
                          • October 2008: Switched to Slate to build a Luigi's Mansion replica; Slick & Robo became friends.
                          • Built a 4-player Pong minigame using the new brick events system.
                          • Hosted MegaScience (testing his chatbot) & Crono; Crono released my Camera Events idea without credit.
                          • Ephialtes scoped out my server ahead of RTB's launch and leaked an IGSO eval Super Admin exploit (quickly patched); MoeCheese also visited.
                          • Audited & optimized FFC (spray-can colors) and IGSO post-RTB2; Slick & Robo defended me against the Ephialtes/Trader/Jookia RTB "dethrone" thread.
                          • Silently patched a brick-events server crash with an auto-ban trap, catching a would-be griefer red-handed.
2009–2011   (Age 19–21)   • Stepped back from the community after getting an IRL job with Liquid Snake; refined mods privately without hosting or releasing.
2010–2015   (Age 20–25)   • Liquid Snake & Nicholas D. Wolfwood moved out of state; reconnected IRL with ShadowLink & friends.
                          • Focused on PS3/Xbox 360 modding & repair, built a mini-ITX HTPC, and worked on Blockland mods privately.
2015-11-27  (Age 26)      • Created early modernized versions of Script_FFC and custom player armors.
Early 2016  (Age 26)      • Maxwell reached out for an "Old Blocklanders Reunion" and suggested uploading my mods to GitHub as a coding portfolio.
2016-06-04  (Age 26)      • Blockland repository created; initial commit of FFC, IGO, and Multi-Tool.
2016-06-05  (Age 26)      • IGO chat hook rewrite; Script_IGO extracted to dedicated repo.
2016-08-20  (Age 26)      • Script_FFC extracted to standalone repository.
2016-08-21  (Age 26)      • Remaining tools extracted; repository tree emptied.
2016–2026   (Age 26–37)   • Repurposed for IGSO; dormant period.
2024        (Age 34–35)   • SlickSilver555 messaged on Steam acknowledging Fooly laid his coding foundations.
2026-11-21  (Age 37)      • Modernization begins: Event_setPlayerTransform math overhaul.
2026-11-22  (Age 37)      • System_FFC decoupled into core + plugins; Script_NewOrbRE salvaged.
2026-11-28  (Age 37)      • StaticMap_Bedroom_Vanilla ported, contoured collision restored.
2026-11-29  (Age 37)      • 2016 history sanitized; Blockland-Mods unified release on main (GPLv3).
```

---

<div align="center">
  <sub>Preserved for the Blockland community • 2004 – 2026</sub>
</div>

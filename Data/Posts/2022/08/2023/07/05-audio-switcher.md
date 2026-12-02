---
title: A Simple Audio Switch
date: 2023-07-05
image: /images/audio-switcher-header.webp
tags: [Tools]
---

I have a desk with two computers on it. My [laptop](/2020/06/macbook-pro-13-inch-2020/) is used for most things, including work, and the [gaming PC](/2022/11/bistromath-part-2/) is used for, well, gaming. The only hardware that these two share are the monitor, mouse, and speakers. For reasons, they use separate keyboards.

Switching the mouse from one to another is simple as the MX Master 2s can connect to 3 computers and switch with a little button on the bottom. The monitor auto switches and this works because I basically never use both computers at the same time.

But the speakers are annoying.

When connected to the laptop, they're plugged into a USB audio interface connected to my little dock. When connected to the gaming PC, they're plugged into the back of the tower. Both are inconvenient places to get a cable. Not impossible, but switching the cable between them is annoying.

But a simple audio switch is simple, right? That's what I assumed and bought a [cheap 2-in-1-out switch](https://www.amazon.com/gp/product/B093FT2PT5) from Amazon. Success! With a pair of extra headphone-to-headphone cables, both computers can be plugged into the switch at the same time and a single button on the front can toggle between the inputs. What could go wrong?

Turns out a cheap switch is cheap. I'm not sure exactly what failed on it, but my guess is the actual button was failing to bridge the contacts and I kept losing the left channel. It got so bad that I gave up on the switch and went back to moving the cable.

Than I had the same thought again. A simple audio switch is simple, right? What's even needed to make one? Three headphone jacks, a switch, and some wire. Seems like I could make that on a breadboard. So I went to [Adafruit](https://www.adafruit.com) and ordered some things:

- 3 [breadboard-friendly headphone jacks](https://www.adafruit.com/product/1699)
- 2 [breadboard-friendly SPDT (single pull, double throw) switches](https://www.adafruit.com/product/805)
- A [tiny breadboard](https://www.adafruit.com/product/65)
- Some [short M/M jumper wires](https://www.adafruit.com/product/1956)

All together, it was about the same price as the pre-built switch. Wire it all up and this is what you get:

![A small breadboard with lots of wires on it, some headphone jacks, and a pair of switches](/images/audio-switcher.webp)

It looks like a mess, I know. The main issue is that I wanted it all to be on the breadboard so I needed a switch that could slot into a breadboard. For this project, I needed a DPDT (double pull, double throw) switch to simultaneously switch between the inputs and handle the left/right channels. Adafruit only had SPDT breadboard switches so I got two (each control one channel). Combine that with the headphone jacks which barely fit on this little breadboard and it got crowded fast.

Here's a [crude circuit diagram](/images/audio-switcher-circuit.webp). I'm sure some audiophiles will hate this and it's probably something to do with the grounds all being joined, but it works fine and my speakers are cheap anyway. I'd love to replace the two switches with a single DPDT switch because it's a bit weird to control each channel separately, but it's a minor issue and I don't switch often enough to care.

I'm happy with it. Plus if something fails, the components are easy to swap out.

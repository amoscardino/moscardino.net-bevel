---
title: Bistromath Part 2
date: 2022-11-29
description: Ugh.
image: images/bistromath-2.webp
tags: [Games, PC Build]
---

It's somehow been three months since my last PC build update. Since then I've gotten almost every component I need to make this a completely new build:

- CPU Cooler - [DeepCool AK400 (White)](https://www.microcenter.com/product/649397/AK400_WH_Performance_CPU_Cooler_-_White;_4_Direct_Touch_Copper_Heat_Pipes;_120mm_Fluid_Dynamic_Bearing_PWM_Fans;_220W_TDP)
    - I picked this up for about $35 from MicroCenter and it's incredible. Quiet as hell since it's way more cooling than my processor (i5-12400) needs. Excellent.
- RAM - [Corsair 16GB (2x8GB) DDR-3200 kit](https://www.microcenter.com/product/637453/corsair-vengeance-lpx-16gb-(2-x-8gb)-ddr4-3200-c16-dual-channel-desktop-memory-kit-cmk16gx4m2e3200-black)
    - It's memory. It's fine.
- SSD - [Inland Performance Plus 1TB PCIe 4.0 NVMe SSD](https://www.microcenter.com/product/642169/Performance_Plus_1TB_3D_TLC_NAND_PCIe_Gen_4_x4_NVMe_M2_Internal_SSD)
    - Inland is MicroCenter's in-house brand and their SSDs are incredible, as long as you stay away from the really cheap ones that have no cache.
- Power Supply - [Corsair RM850](https://www.newegg.com/corsair-rm850-cp-9020232-na-850w/p/N82E16817139278)
    - It's nothing special but has the wattage and efficiency I need for whatever GPU I finally end up with. The white cables are nice, though.

But those aren't the interesting things. The GPU is.

I ended the last post saying I budgeted $500 for the GPU. I mentioned the Nvidia RTX 3070 as a possible option, but that doesn't seem like a good value for that price now. Unlike their equivalent AMD cards, the Nvidia ones haven't come down in price so paying MSRP on a card that is now more than two years old is just terrible. So I looked at those equivalent AMD cards. If you don't need ray tracing, then the AMD RX 6000 series cards are an _incredible_ value.

At the price I want, the RX 6700 XT and RX 6750 XT are the prime candidates so I was keeping an eye on the [r/BuildAPCSales](https://old.reddit.com/r/buildapcsales) subreddit. I was even eyeing some RX 6800 XTs in case they dipped below $500.

Then on Thanksgiving, I thought I found the sale for me: an [XFX Speedster SWFT309 RX 6700 XT](https://smile.amazon.com/dp/B08YKCC8XD) for $350 from Amazon.

Swapping GPUs is not a fun process. Display drivers are touchy so I used the recommended approach of using DDU (Display Driver Uninstaller) to remove the Nvidia drivers before installing the AMD drivers. It all seemed to work well so I fired up F1 22 and cracked the graphics settings to near ultra (which is just ultra with the ray tracing settings disabled) and was floored as it ran at 1440p and 144fps.

_Awesome_

Then the screen went black.

The sound was still going and the game was still responding to controller inputs, but there was no picture. After a second or two it came back. A minute later it happened again.

_Shit_

I ran DDU again, reinstalled the drivers, and tried again and the random black screens kept happening.

I reinstalled Windows 11 (and the drivers) again, but it kept happening. I forced the PCI slot to use PCI 3.0 instead of 4.0, but it still happened. I tried different games and it also still happened. I installed Windows 10 (cleanly, wiping the whole SSD) and it _still_ happened.

So the card is on it's way back to Amazon.

Now I don't know what to do. Is this a problem with all RX 6700s? It this just a problem with that XFX model? I don't know. I guess I go back to monitoring Reddit for sales and maybe try another card.

---
title: LinkThing
date: 2023-03-22
description: An iOS app for linkding.
image: /images/linkthing.webp
tags: [Ionic, React, Development, Apps]
---

I made a new app! It's called LinkThing and it's an iOS app for linkding.

[Download from the App Store](https://apps.apple.com/us/app/linkthing/id1666031776)

---

First some background. [linkding](https://github.com/sissbruecker/linkding) is a self-hosted bookmarking service very similar to [Pinboard](https://pinboard.in). I've used Pinboard for many years and only recently switched to linkding. I do like Pinboard (and I still browse the [popular links](https://pinboard.in/popular) frequently), but the service seemed to be unmaintained for a while and I thought that I could try self-hosting bookmarks.

Linkding was very easy to get running in Docker on my Synology and now I control my own bookmarks. But while the web UI is nice, there just weren't any options for an iOS app.

So I made my own.

It's very similar, structurally, to my [Stir Trek app](/2022/04/stir-trek-v6/) in that it's built using [Ionic](https://ionicframework.com) and [React](https://react.dev) and it even shares many of the same components. I've actually built a few utility apps this way and LinkThing is just the first one I'm willing to release.

I've been using it for a few months and it's quite nice. It's pretty basic, but it let's you easily browse your bookmarks, with a default filter for unread. You can search all of your bookmarks, and you can mark bookmarks as read/unread. There's even a way to edit bookmarks. Tapping on one will open it in a Safari view so you can read what you've saved all within the app.

There are several improvements that I would love to make, namely creating a new bookmark (especially from a share sheet where I currently use [a shortcut](https://github.com/sissbruecker/linkding/blob/master/docs/how-to.md#create-a-share-action-on-ios-for-adding-bookmarks-to-linkding)). Doing so from an Ionic app seems difficult, but it's something I'd really love to make work.

The whole thing is open-source so you can go [see how it's built](https://github.com/amoscardino/linkthing). You can also [submit new issues](https://github.com/amoscardino/linkthing/issues) for fixes or new features there. No promises on when I'll get around to them, but I'll keep an eye on the repo.

> Like with the Stir Trek app, this one is iOS only for now. It won't work as a PWA because linkding's API doesn't send the right CORS headers to allow it to be called from a browser. As for Android, I still don't have an Android dev environment set up, but maybe this will push me to do so and release this app on the Play Store.

---

## Update 1.1

I've added the ability to create a bookmark from within the app! It's not a share extension, but it will attempt to read any URL from your clipboard and auto-fill the form. It's not perfect, but I've found it to be a very good experience. The update is available now from the App Store.

---

## Update 1.2

Tag support is here! As well as some new settings and features suggested via GitHub!

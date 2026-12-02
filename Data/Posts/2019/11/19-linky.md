---
title: Linky
description: Command line website scanner to find broken links.
date: 2019-11-19
tags: [Development, .NET]
---

I made a little tool. It's called [Linky](https://github.com/amoscardino/linky).

I was inspired by a tool that I saw on Twitter called [Linkinator](https://github.com/JustinBeckwith/linkinator) and I thought it would be fun to try to replicate it using C# and .NET Core. And it turned out good enough that I made the repo public.

It's really simple to use. All you need is a URL to check.

```bash
linky moscardino.net
```

The page is then downloaded and parse for links. Each link is then checked and you'll get a report on which ones don't work.

If you want to have some fun, and have a bit of time, add the `-r` flag to have it recursively parse all internal pages and check those links, too. It should avoid checking the same link multiple times.

There's lots of improvements I'd like to make to it:

- Parallelize it. URLs are checked one at a time and this is kind of slow. It should be able to work in batches.
- Fix issues with `301`s and sites that don't seem to like being called from `HttpClient`. May need some user-agent trickery.
- Show where the URL was referred from to help identify _where_ the broken link is.
    - Maybe a tree view?
- Check for broken images and such, maybe?
- Refactoring to make it less awful to look at.

Even if I never get around to making any changes to it, I'm happy with Linky. It was fun to build and I've already fixed a bunch of links on my own site.

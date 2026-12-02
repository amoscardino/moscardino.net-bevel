---
title: Placeholder Matching
date: 2016-09-12
description: Matching input and dropdown placeholder styles (mostly).
tags: [Web, Development]
alias: /2016-09-12-placeholder-matching/index.html
---

This issue came up at work today. On the site we're working on, placeholders are a light gray (as they usually are), and actual values in the inputs and dropdowns are supposed to be blue (I used red below for clarity). But dropdowns in HTML don't really have a placeholder equivalent. Rather they have options with no values. I call them dummy options. Options are, well, [difficult to style](https://css-tricks.com/dropdown-default-styling/).

Here's the issue we had:

<p data-height="480" data-theme-id="0" data-slug-hash="zKAGEJ" data-default-tab="result" data-user="amoscardino" data-embed-version="2" class="codepen">See the Pen <a href="http://codepen.io/amoscardino/pen/zKAGEJ/">Placeholder Matching Problem</a> by Andrew Moscardino (<a href="http://codepen.io/amoscardino">@amoscardino</a>) on <a href="http://codepen.io">CodePen</a>.</p>

And my proposed solution:

<p data-height="480" data-theme-id="0" data-slug-hash="vXLYmx" data-default-tab="result" data-user="amoscardino" data-embed-version="2" class="codepen">See the Pen <a href="http://codepen.io/amoscardino/pen/vXLYmx/">Placeholder Matching Solution</a> by Andrew Moscardino (<a href="http://codepen.io/amoscardino">@amoscardino</a>) on <a href="http://codepen.io">CodePen</a>.</p>

I normally don't like using JavaScript to solve these sorts of issues, but it's helpful here. We use the knowledge that our dropdown dummy option value is a [false-y](https://developer.mozilla.org/en-US/docs/Glossary/Falsy) value in JavaScript to add a class if we are currently showing the placeholder value and update the color appropriately.

My solution has some issues, but works pretty well for the site we're doing.

<script async src="//assets.codepen.io/assets/embed/ei.js"></script>

---
title: FTP Deployments with Hexo
date: 2016-09-14
description: Automating deployments with Hexo
tags: [Hexo, Blog]
alias: /2016-09-14-hexo-deploy-ftp/index.html
---

I think this might be the last big missing puzzle piece to this blog: easy deployments.

[Hexo](https://hexo.io/), being generally awesome, has a [deploy](https://hexo.io/docs/one-command-deployment) command built into the CLI. You can get various plugins (as npm packages) for various kinds of deployments. I'm only really interested in [FTP](https://github.com/hexojs/hexo-deployer-ftpsync).

But I had run into issues using the deployment before. See, I have a couple of sites that are not part of the blog. They are standalone sites that live in folders under the site root. By default, the FTP plugin will blow away whatever is in the remote folder before deploying. This is less than ideal.

In the sample options, though, is an `ignore` property. Good luck finding documentation about it, there's very little. In essence, the FTP plugin is a wrapper around [`ftpsync`](https://github.com/evanplaice/node-ftpsync), a node FTP module. In the docs for that module is this nugget: `ignore - the list of file patterns to ignore`. Vague, but helpful.

I still couldn't find many examples of using it, so armed with that little bit of help and a hunch that it was using [globs](https://github.com/isaacs/node-glob#glob-primer), I tried to configure my own site. And it worked!

```yaml _config.yml
deploy:
    type: ftpsync
    host: 
    user: 
    pass: 
    remote: /public_html
    ignore:
        - .htaccess
        - /wedding
        - /lexitiles
        - /cgi-bin
    verbose: true
```

Now I can use `hexo deploy --generate` to generate and deploy the site in one go. The files and folders specified are left alone. Perfect!

Only one little weird issue remains: on Windows, that command doesn't exit properly. It finishes just fine, but I have to use <kbd>CTRL</kbd>+<kbd>C</kbd> to get back to a normal command prompt. Ah, well.

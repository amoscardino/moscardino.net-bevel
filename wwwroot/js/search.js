
(async function () {
    // Load the pre-processed data from the json file
    let postsPromise = fetch('/posts.json');
    let indexPromise = fetch('/lunr-index.json');

    let [postsResponse, indexResponse] = await Promise.all([postsPromise, indexPromise]);
    let [postsData, indexData] = await Promise.all([postsResponse.json(), indexResponse.json()]);

    let lunrIndex = lunr.Index.load(indexData);
    let posts = postsData;

    document.getElementById('Search').classList.remove('u-hidden');

    // From: https://davidwalsh.name/function-debounce
    const debounce = (func, wait, immediate) => {
        let timeout;

        return function () {
            let context = this;
            let args = arguments;
            let later = function () {
                timeout = null;

                if (!immediate)
                    func.apply(context, args);
            };

            let callNow = immediate && !timeout;

            clearTimeout(timeout);
            timeout = setTimeout(later, wait);

            if (callNow)
                func.apply(context, args);
        };
    };

    const writeToPage = html => document.getElementById('SearchResults').innerHTML = html;

    const createTitleBox = text => {
        return `
            <div class="post post--listitem post--archive-tag">
                <div class="post__inner">
                    <p class="post__body">${text}</p>
                </div>
            </div>
        `;
    };

    const createSearchResult = post => {
        let descriptionHtml = post.description && post.description.length
            ? `<p class="post__description">${post.description}</p>`
            : '';

        return `
            <a href="${post.path}" class="post post--listitem">
                <div class="post__date">${post.date}</div>
                <div class="post__inner ${post.thumbnail ? 'post__inner--with-image' : ''}"
                        style="--post-image: url('${post.thumbnail || ''}');">
                    <h2 class="post__title">${post.title}</h2>
                    ${descriptionHtml}
                </div>
            </a>
        `;
    };

    const performSearch = (term) => {
        if (!term.length) {
            // Clear any previous results and exit
            writeToPage('');
            return;
        }

        // Get the results from lunr
        let results = lunrIndex.search(term);
        let content = '';

        if (results.length) {
            // Convert the results to an HTML string
            content = results
                .filter((_, i) => i < 10) // Top 10 results only
                .map(result => ({ ...posts[result.ref], score: result.score }))
                .map(post => createSearchResult(post))
                .join('');
        }
        else
            content = createTitleBox(`No results found for <strong>${term}</strong>.`);

        // Update the page
        writeToPage(content);

    };

    // We are going to use a debounced search function so we can wait for the user to finish typing
    const debouncedSearch = debounce(performSearch, 150);

    // Then call the debounced search whenever the input value changes
    document.getElementById('SearchInput').addEventListener('input', e => {
        debouncedSearch(e.target.value);
    });

    // Once we are ready, push focus to the search box
    document.getElementById('SearchInput').focus();
})();

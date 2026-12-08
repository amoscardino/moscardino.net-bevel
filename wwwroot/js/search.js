import MiniSearch from './minisearch.js';

const container = document.getElementById('Search');
const input = document.getElementById('SearchInput');
const results = document.getElementById('SearchResults');
const noResults = document.getElementById('SearchNoResults');
const template = document.getElementById('SearchResult');

const docs = await fetch(container.dataset.index).then(r => r.json());

const index = new MiniSearch({
  fields: ['title', 'description', 'tags', 'body'],
  storeFields: ['title', 'url', 'date', 'description', 'thumbnail'],
  extractField: (doc, field) => field === 'tags' ? doc.tags.join(' ') : doc[field],
  searchOptions: {
    boost: { title: 3, tags: 2, description: 1.5 },
    prefix: true,
    fuzzy: 0.2,
    combineWith: 'AND'
  }
});
index.addAll(docs);

const render = (hit) => {
  const item = template.content.cloneNode(true);
  item.querySelector('a').href = hit.url;
  item.querySelector('.post__date').textContent = hit.date;
  item.querySelector('.post__title').textContent = hit.title;

  const description = item.querySelector('.post__description');
  if (hit.description) {
    description.textContent = hit.description;
  }
  else {
    description.remove();
  }

  if (hit.thumbnail) {
    var inner = item.querySelector('.post__inner');
    inner.style.setProperty('--post-image', `url('${hit.thumbnail}')`);
    inner.classList.add('post__inner--with-image');
  }

  return item;
}

const search = () => {
  const query = input.value.trim();
  const hits = query ? index.search(query) : [];

  results.replaceChildren(...hits.map(render));
  results.hidden = hits.length === 0;
  noResults.hidden = !query || hits.length > 0;

  // Keep the query in the URL so a search can be linked to and survives back/forward.
  const url = new URL(location.href);

  if (query) {
    url.searchParams.set('q', query);
  }
  else {
    url.searchParams.delete('q');
  }

  history.replaceState(null, '', url);
}

input.value = new URLSearchParams(location.search).get('q') ?? '';
input.addEventListener('input', search);
container.classList.remove('u-hidden');
input.focus();
search();

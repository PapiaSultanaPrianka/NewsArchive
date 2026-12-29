const VERSION = "meridian-v5";
const STATIC_CACHE = VERSION + "-static";
const IMAGE_CACHE = VERSION + "-images";
const STORY_CACHE = VERSION + "-stories";
const MAX_IMAGES = 60;
const MAX_STORIES = 20;
const STORY_PATH = /^\/news\/(\d+)(?:\/|$)/;
const OFFLINE_URL = "/offline.html";
const PRECACHE = [
    OFFLINE_URL,
    "/js/offline.js",
    "/favicon.ico",
    "/images/brand/icon-192.png",
    "/images/brand/logo-mark-ink.svg",
    "/images/brand/logo-mark-light.svg",
    "/lib/bootstrap/dist/css/bootstrap.min.css",
    "/lib/bootstrap/dist/js/bootstrap.bundle.min.js",
    "/lib/jquery/dist/jquery.min.js"
];
const STATIC_PREFIXES = ["/css/", "/js/", "/lib/", "/images/brand/", "/images/articles/", "/images/avatars/", "/uploads/"];
const IMAGE_PREFIXES = ["/images/articles/", "/images/avatars/", "/uploads/"];

self.addEventListener("install", function (event) {
    event.waitUntil(caches.open(STATIC_CACHE).then(function (cache) {
        return cache.addAll(PRECACHE.map(function (url) { return new Request(url, { cache: "reload" }); }));
    }).then(function () {
        return self.skipWaiting();
    }));
});

self.addEventListener("activate", function (event) {
    event.waitUntil(caches.keys().then(function (keys) {
        return Promise.all(keys.filter(function (key) {
            return key.indexOf(VERSION) !== 0;
        }).map(function (key) {
            return caches.delete(key);
        }));
    }).then(function () {
        return self.clients.claim();
    }));
});

function isStatic(url) {
    return STATIC_PREFIXES.some(function (prefix) { return url.pathname.indexOf(prefix) === 0; });
}

function isImage(url) {
    return IMAGE_PREFIXES.some(function (prefix) { return url.pathname.indexOf(prefix) === 0; });
}

function trim(cache, max) {
    return cache.keys().then(function (keys) {
        return Promise.all(keys.slice(0, Math.max(0, keys.length - max)).map(function (key) { return cache.delete(key); }));
    });
}

function savedStoryUrl(url) {
    const match = STORY_PATH.exec(url.pathname);
    return match ? "/news/" + match[1] + "/saved" : null;
}

function saveStory(savedUrl) {
    return caches.open(STORY_CACHE).then(function (cache) {
        return fetch(savedUrl, { credentials: "omit", cache: "no-store" }).then(function (copy) {
            if (!copy.ok && copy.status !== 404) return undefined;
            return cache.delete(savedUrl).then(function () {
                return copy.ok ? cache.put(savedUrl, copy) : undefined;
            });
        }).then(function () {
            return trim(cache, MAX_STORIES);
        });
    }).catch(function () { });
}

function offlinePage(savedUrl) {
    const saved = savedUrl
        ? caches.open(STORY_CACHE).then(function (cache) { return cache.match(savedUrl); })
        : Promise.resolve(undefined);
    return saved.then(function (copy) { return copy || caches.match(OFFLINE_URL); });
}

self.addEventListener("fetch", function (event) {
    const request = event.request;
    if (request.method !== "GET") return;

    const url = new URL(request.url);
    if (url.origin !== self.location.origin) return;

    if (request.mode === "navigate") {
        const savedUrl = savedStoryUrl(url);
        event.respondWith(fetch(request).then(function (response) {
            if (savedUrl) event.waitUntil(saveStory(savedUrl));
            return response;
        }).catch(function () {
            return offlinePage(savedUrl);
        }));
        return;
    }

    if (isStatic(url)) {
        const image = isImage(url);
        event.respondWith(caches.open(image ? IMAGE_CACHE : STATIC_CACHE).then(function (cache) {
            return cache.match(request).then(function (cached) {
                const network = fetch(request).then(function (response) {
                    if (response.ok && response.type === "basic") {
                        const copy = response.clone();
                        cache.delete(request, { ignoreSearch: true }).then(function () {
                            return cache.put(request, copy);
                        }).then(function () {
                            if (image) trim(cache, MAX_IMAGES);
                        });
                    }
                    return response;
                }).catch(function () {
                    return cached;
                });
                return cached || network;
            });
        }));
    }
});

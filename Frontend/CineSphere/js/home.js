const token = localStorage.getItem("token");
const user = JSON.parse(localStorage.getItem("user"));

const adminLink = document.getElementById("adminLink");
const logoutBtn = document.getElementById("logoutBtn");

const publicFeedBtn = document.getElementById("publicFeedBtn");
const followingFeedBtn = document.getElementById("followingFeedBtn");
const feedList = document.getElementById("feedList");

const topRatedList = document.getElementById("topRatedList");
const recommendationsList = document.getElementById("recommendationsList");

if (!token || !user) {
    window.location.href = "login.html";
}

if (user && user.role === "Admin") {
    adminLink.classList.remove("hidden");
}

logoutBtn.addEventListener("click", function () {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.href = "login.html";
});

function renderReviews(reviews) {
    feedList.innerHTML = "";

    if (!reviews.length) {
        feedList.innerHTML = "<p>Henüz inceleme yok.</p>";
        return;
    }

    reviews.forEach(review => {
        const card = document.createElement("article");
        card.className = "review-card";

        card.innerHTML = `
            <div class="review-header">
                <strong>${review.username}</strong>
                <span>${review.rating}/10</span>
            </div>
            <h3>
                <a href="movie-detail.html?id=${review.movieId}">
                    ${review.movieTitle}
                </a>
            </h3>
            <p>${review.reviewText || ""}</p>
            <small>${review.visibility} • ${new Date(review.createdAt).toLocaleString("tr-TR")}</small>
        `;

        feedList.appendChild(card);
    });
}

async function loadPublicFeed() {
    publicFeedBtn.classList.add("active-tab");
    followingFeedBtn.classList.remove("active-tab");

    const response = await fetch(`${API_BASE_URL}/Reviews/feed`);
    const reviews = await response.json();

    renderReviews(reviews);
}

async function loadFollowingFeed() {
    followingFeedBtn.classList.add("active-tab");
    publicFeedBtn.classList.remove("active-tab");

    const response = await fetch(`${API_BASE_URL}/Reviews/following-feed/${user.id}`);
    const reviews = await response.json();

    renderReviews(reviews);
}

function renderSideMovies(container, movies) {
    container.innerHTML = "";

    if (!movies.length) {
        container.innerHTML = "<p>Liste boş.</p>";
        return;
    }

    movies.forEach(movie => {
        const item = document.createElement("a");
        item.className = "side-movie-item";
        item.href = `movie-detail.html?id=${movie.id}`;

        item.innerHTML = `
            <img src="${movie.posterUrl || 'https://via.placeholder.com/80x120?text=CineSphere'}" alt="${movie.title}">
            <div>
                <strong>${movie.title}</strong>
                <p>${movie.releaseYear || ""} • IMDb ${movie.imdbRating || "-"}</p>
            </div>
        `;

        container.appendChild(item);
    });
}

async function loadTopRated() {
    const response = await fetch(`${API_BASE_URL}/Movies/top-rated`);
    const movies = await response.json();

    renderSideMovies(topRatedList, movies);
}

async function loadRecommendations() {
    const response = await fetch(`${API_BASE_URL}/Recommendations/${user.id}`);
    const movies = await response.json();

    renderSideMovies(recommendationsList, movies);
}

publicFeedBtn.addEventListener("click", loadPublicFeed);
followingFeedBtn.addEventListener("click", loadFollowingFeed);

loadPublicFeed();
loadTopRated();
loadRecommendations();
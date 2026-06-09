const movieDetail = document.getElementById("movieDetail");
const reviewsList = document.getElementById("reviewsList");
const reviewForm = document.getElementById("reviewForm");
const reviewMessage = document.getElementById("reviewMessage");
const favoriteBtn = document.getElementById("favoriteBtn");
const wantToWatchBtn = document.getElementById("wantToWatchBtn");
const watchedBtn = document.getElementById("watchedBtn");
const actionMessage = document.getElementById("actionMessage");
const logoutBtn = document.getElementById("logoutBtn");
const adminLink = document.getElementById("adminLink");

const token = localStorage.getItem("token");
const user = JSON.parse(localStorage.getItem("user"));

if (!token) {
    window.location.href = "login.html";
}

if (user && user.role === "Admin") {
    adminLink.classList.remove("hidden");
}

if (logoutBtn) {
    logoutBtn.addEventListener("click", function () {
        localStorage.removeItem("token");
        localStorage.removeItem("user");
        window.location.href = "login.html";
    });
}

const params = new URLSearchParams(window.location.search);
const movieId = params.get("id");

if (!movieId) {
    movieDetail.innerHTML = "<p>Film/dizi bulunamadı.</p>";
}

async function loadMovieDetail() {
    try {
        const response = await fetch(`${API_BASE_URL}/Movies/${movieId}`);
        const movie = await response.json();

        movieDetail.innerHTML = `
            <img class="detail-poster" src="${movie.posterUrl || 'https://via.placeholder.com/300x450?text=CineSphere'}" alt="${movie.title}">
            <div class="detail-info">
                <h2>${movie.title}</h2>
                <p>${movie.description || ""}</p>
                <p><strong>Yıl:</strong> ${movie.releaseYear || "-"}</p>
                <p><strong>Tür:</strong> ${movie.genre || "-"}</p>
                <p><strong>Tip:</strong> ${movie.type}</p>
                <p><strong>Yönetmen:</strong> ${movie.director || "-"}</p>
                <p><strong>Oyuncular:</strong> ${movie.mainCast || "-"}</p>
                <p><strong>IMDb:</strong> ${movie.imdbRating || "-"}</p>
            </div>
        `;
    } catch (error) {
        movieDetail.innerHTML = "<p>Detay bilgisi yüklenirken hata oluştu.</p>";
    }
}

async function loadReviews() {
    try {
        const response = await fetch(`${API_BASE_URL}/Reviews/movie/${movieId}`);
        const reviews = await response.json();

        reviewsList.innerHTML = "";

        if (!reviews.length) {
            reviewsList.innerHTML = "<p>Henüz inceleme yok.</p>";
            return;
        }

        reviews.forEach(review => {
            const item = document.createElement("article");
            item.className = "review-card";

            item.innerHTML = `
                <div class="review-header">
                    <strong>${review.username}</strong>
                    <span>${review.rating}/10</span>
                </div>
                <p>${review.reviewText || ""}</p>
                <small>${review.visibility} • ${new Date(review.createdAt).toLocaleString("tr-TR")}</small>

                <div class="comment-area">
                    <button type="button" class="secondary-btn" onclick="toggleComments(${review.id})">
                        Yorumları göster
                    </button>

                    <div id="comments-${review.id}" class="comments-box hidden"></div>

                    <form class="comment-form" onsubmit="submitComment(event, ${review.id})">
                        <input type="text" id="comment-input-${review.id}" placeholder="Yorum yaz..." required>
                        <button type="submit">Gönder</button>
                    </form>
                </div>
            `;

            reviewsList.appendChild(item);
        });
    } catch (error) {
        reviewsList.innerHTML = "<p>İncelemeler yüklenirken hata oluştu.</p>";
    }
}

if (reviewForm) {
    reviewForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const rating = Number(document.getElementById("rating").value);
        const visibility = document.getElementById("visibility").value;
        const reviewText = document.getElementById("reviewText").value;

        try {
            const response = await fetch(`${API_BASE_URL}/Reviews`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    userId: user.id,
                    movieId: Number(movieId),
                    rating: rating,
                    reviewText: reviewText,
                    visibility: visibility
                })
            });

            const data = await response.text();

            if (!response.ok) {
                reviewMessage.textContent = data;
                reviewMessage.className = "message error";
                return;
            }

            reviewMessage.textContent = "İnceleme başarıyla paylaşıldı.";
            reviewMessage.className = "message success";
            reviewForm.reset();

            loadReviews();
        } catch (error) {
            reviewMessage.textContent = "İnceleme gönderilirken hata oluştu.";
            reviewMessage.className = "message error";
        }
    });
}



async function toggleComments(reviewId) {
    const commentsBox = document.getElementById(`comments-${reviewId}`);

    if (!commentsBox.classList.contains("hidden")) {
        commentsBox.classList.add("hidden");
        return;
    }

    commentsBox.classList.remove("hidden");
    commentsBox.innerHTML = "<p>Yorumlar yükleniyor...</p>";

    try {
        const response = await fetch(`${API_BASE_URL}/Comments/review/${reviewId}`);
        const comments = await response.json();

        if (!comments.length) {
            commentsBox.innerHTML = "<p>Henüz yorum yok.</p>";
            return;
        }

        commentsBox.innerHTML = comments.map(comment => `
            <div class="comment-item">
                <strong>${comment.username}</strong>
                <p>${comment.commentText}</p>
                <small>${new Date(comment.createdAt).toLocaleString("tr-TR")}</small>
            </div>
        `).join("");
    } catch (error) {
        commentsBox.innerHTML = "<p>Yorumlar yüklenirken hata oluştu.</p>";
    }
}

async function submitComment(event, reviewId) {
    event.preventDefault();

    const input = document.getElementById(`comment-input-${reviewId}`);
    const commentText = input.value.trim();

    if (!commentText) {
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/Comments`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                reviewId: reviewId,
                userId: user.id,
                commentText: commentText
            })
        });

        if (!response.ok) {
            alert("Yorum eklenirken hata oluştu.");
            return;
        }

        input.value = "";

        const commentsBox = document.getElementById(`comments-${reviewId}`);
        commentsBox.classList.remove("hidden");

        await toggleComments(reviewId);
        await toggleComments(reviewId);
    } catch (error) {
        alert("Sunucuya bağlanırken hata oluştu.");
    }
}

async function addFavorite() {
    try {
        const response = await fetch(`${API_BASE_URL}/Favorites`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                userId: user.id,
                movieId: Number(movieId)
            })
        });

        const data = await response.text();

        if (!response.ok) {
            actionMessage.textContent = data;
            actionMessage.className = "message error";
            return;
        }

        actionMessage.textContent = "Favorilere eklendi.";
        actionMessage.className = "message success";
    } catch (error) {
        actionMessage.textContent = "Favoriye eklenirken hata oluştu.";
        actionMessage.className = "message error";
    }
}

async function addWatchlist(status) {
    try {
        const response = await fetch(`${API_BASE_URL}/Watchlists`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                userId: user.id,
                movieId: Number(movieId),
                status: status
            })
        });

        const data = await response.text();

        if (!response.ok) {
            actionMessage.textContent = data;
            actionMessage.className = "message error";
            return;
        }

        actionMessage.textContent = data;
        actionMessage.className = "message success";
    } catch (error) {
        actionMessage.textContent = "İzleme listesi güncellenirken hata oluştu.";
        actionMessage.className = "message error";
    }
}

if (favoriteBtn) {
    favoriteBtn.addEventListener("click", addFavorite);
}

if (wantToWatchBtn) {
    wantToWatchBtn.addEventListener("click", function () {
        addWatchlist("WantToWatch");
    });
}

if (watchedBtn) {
    watchedBtn.addEventListener("click", function () {
        addWatchlist("Watched");
    });
}

loadMovieDetail();
loadReviews();
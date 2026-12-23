function setView() {
   updateView(router[model.app.currentPage]);
   if (model.app.currentPage === "match") prepareMatch();
}

function setViewFromHash() {
   const [page, number] = location.hash.slice(1).split("/");
   const match = model.data.matches.find((match) => match.number === Number(number));
   const isMatchPage = page === "match" && match;
   if (isMatchPage) model.viewState.arena.matchNumber = match.number;
   model.viewState.arena.isPlaying = false;
   model.viewState.arena.message = "";
   model.app.currentPage = isMatchPage ? "match" : "home";
   setView();
   window.scrollTo(0, 0);
}

async function loadTournament() {
   try {
      model.data.teams = await getTeams();
      model.data.matches = await getMatches();
      model.data.table = await getTable();
      createMissingPictures();
      model.app.errorMessage = "";
   } catch (error) {
      model.app.errorMessage = error.message;
   }
}

async function refreshTournament() {
   await loadTournament();
   setView();
}

async function startPage() {
   await loadTournament();
   window.onhashchange = setViewFromHash;
   setViewFromHash();
}

startPage();

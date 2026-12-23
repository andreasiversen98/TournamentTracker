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
   model.app.currentPage = isMatchPage ? "match" : "home";
   setView();
   window.scrollTo(0, 0);
}

createSampleTournament();
window.onhashchange = setViewFromHash;
setViewFromHash();

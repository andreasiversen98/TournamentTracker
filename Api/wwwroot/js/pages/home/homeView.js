function homeView() {
   return /*html*/ `
      <div class="home-intro">
         <header class="home-header">
            <div>
               <h1>Turnering</h1>
               <p class="home-description">Alle lagene møtes én gang, og hver kamp tegner sitt eget bilde.</p>
            </div>
            <div class="home-status">
               <div class="home-actions">
                  ${getMatchStatus()}
                  ${getNewTournamentButton()}
               </div>
               ${getNextMatchLink()}
            </div>
         </header>
         ${model.app.errorMessage ? /*html*/ `<p class="home-message">${escapeHtml(model.app.errorMessage)}</p>` : teamLineupComponent() + matchSetupComponent()}
      </div>
      <main>
         ${matchGalleryComponent()}
         ${standingsComponent()}
      </main>
   `;
}

function getMatchStatus() {
   const matchCount = model.data.matches.length;
   if (matchCount === 0) return "";
   return /*html*/ `<p>${countPlayedMatches()} av ${matchCount} kamper er spilt</p>`;
}

function getNewTournamentButton() {
   if (model.data.teams.length === 0) return "";
   return /*html*/ `<button class="button button-quiet" onclick="startNewTournament()">Ny turnering</button>`;
}

function getNextMatchLink() {
   const match = getNextMatch();
   if (!match) return "";
   return /*html*/ `<a class="button" href="#match/${match.number}">Neste kamp: ${escapeHtml(match.home)} mot ${escapeHtml(match.away)}</a>`;
}

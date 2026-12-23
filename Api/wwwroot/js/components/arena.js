function arenaComponent() {
   const match = getSelectedMatch();
   return /*html*/ `
      <section class="arena">
         <div class="arena-teams">
            <h2 class="arena-team">${getTeamLogo(match.home)} ${match.home}</h2>
            <p class="arena-score" id="score">${match.isPlayed ? `${match.homeGoals} – ${match.awayGoals}` : "0 – 0"}</p>
            <h2 class="arena-team arena-team-away">${match.away} ${getTeamLogo(match.away)}</h2>
         </div>
         <div class="arena-stage">${getArenaPicture(match)}<div class="arena-flash" id="flash"></div></div>
         <div class="arena-controls">
            ${getArenaButtons(match)}
            <p class="arena-message" id="arenaMessage" aria-live="polite"></p>
         </div>
      </section>
   `;
}

function getArenaPicture(match) {
   const label = `${match.home} mot ${match.away}`;
   if (match.isPlayed) return /*html*/ `<img class="arena-picture" src="${model.data.pictures[match.number]}" alt="Bildet av kampen ${label}" />`;
   return /*html*/ `<canvas class="arena-picture" id="arenaCanvas" role="img" aria-label="Kampen ${label}"></canvas>`;
}

function getArenaButtons(match) {
   if (model.viewState.arena.isPlaying) {
      return /*html*/ `
         <button class="button" id="pauseButton" onclick="togglePause()">Pause</button>
         <button class="button button-quiet" onclick="skipToEnd()">Hopp til slutten</button>
      `;
   }
   const homeLink = /*html*/ `<a class="button button-quiet" href="#home">Til turneringen</a>`;
   if (!match.isPlayed) return /*html*/ `<button class="button" onclick="playMatch()">Spill kampen</button>${homeLink}`;

   const nextMatch = getNextMatch();
   if (!nextMatch) return homeLink;
   return /*html*/ `<a class="button" href="#match/${nextMatch.number}">Neste kamp: ${nextMatch.home} mot ${nextMatch.away}</a>${homeLink}`;
}

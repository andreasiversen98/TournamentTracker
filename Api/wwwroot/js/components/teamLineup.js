function teamLineupComponent() {
   let html = "";
   for (const team of model.data.teams) {
      html += /*html*/ `<li>${getTeamLogo(team.name)}<span>${team.name}</span></li>`;
   }
   return /*html*/ `<ul class="team-lineup" aria-label="Lagene i turneringen">${html}</ul>`;
}

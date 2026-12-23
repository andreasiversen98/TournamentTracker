function teamLineupComponent() {
   const { selectedTeams } = model.viewState.matchForm;
   let html = "";
   model.data.teams.forEach((team, index) => {
      const isSelected = selectedTeams.includes(team.name);
      html += /*html*/ `
         <li>
            <button class="team" id="team${index}" aria-pressed="${isSelected}" onclick="selectTeam(${index})">
               ${getTeamLogo(team.name)}
               <span>${escapeHtml(team.name)}</span>
            </button>
         </li>
      `;
   });
   return /*html*/ `
      <ul class="team-lineup ${selectedTeams.length > 0 ? "has-selection" : ""}">
         ${html}
         ${canAddTeams() ? getNewTeamForm() : ""}
      </ul>
   `;
}

function getNewTeamForm() {
   const { name, errorMessage } = model.viewState.teamForm;
   return /*html*/ `
      <li>
         <form class="new-team" onsubmit="addTeam(event)">
            ${getNextTeamLogo()}
            <input
               id="teamName"
               value="${escapeHtml(name)}"
               placeholder="Nytt lag"
               aria-label="Navn på nytt lag"
               aria-describedby="teamError"
               autocomplete="off"
               oninput="model.viewState.teamForm.name = this.value"
            />
            <button class="button button-quiet">Legg til</button>
            <p class="error-message" id="teamError" aria-live="polite">${escapeHtml(errorMessage)}</p>
         </form>
      </li>
   `;
}

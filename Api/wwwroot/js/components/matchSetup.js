function matchSetupComponent() {
   const { selectedTeams, errorMessage } = model.viewState.matchForm;
   return /*html*/ `
      <div class="match-setup" aria-live="polite">
         ${errorMessage ? /*html*/ `<p class="error-message">${escapeHtml(errorMessage)}</p>` : getMatchSetupStep(selectedTeams)}
      </div>
   `;
}

function getMatchSetupStep(selectedTeams) {
   if (model.data.teams.length < 2) return /*html*/ `<p>Legg til minst to lag for å sette opp en kamp.</p>`;
   if (!hasMatchesLeftToAdd()) return "";
   const [home, away] = selectedTeams;
   if (away) return /*html*/ `<button class="button" id="addMatch" onclick="addMatch()">Sett opp ${escapeHtml(home)} mot ${escapeHtml(away)}</button>`;
   if (home) return /*html*/ `<p>Velg motstander for ${escapeHtml(home)}.</p>`;
   return /*html*/ `<p>Velg to lag for å sette opp en kamp.</p>`;
}

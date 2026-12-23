function getNextMatch() {
   return model.data.matches.find((match) => !match.isPlayed);
}

function countPlayedMatches() {
   return model.data.matches.filter((match) => match.isPlayed).length;
}

function canAddTeams() {
   return model.data.matches.length === 0;
}

function hasMatchesLeftToAdd() {
   const teamCount = model.data.teams.length;
   return model.data.matches.length < (teamCount * (teamCount - 1)) / 2;
}

async function startNewTournament() {
   if (!confirm("Vil du starte en ny turnering? Alle lag, kamper og resultater blir slettet.")) return;
   try {
      await deleteTournament();
      model.data.pictures = {};
      model.viewState.teamForm = { name: "", errorMessage: "" };
      model.viewState.matchForm = { selectedTeams: [], errorMessage: "" };
   } catch {}
   await refreshTournament();
   document.getElementById("teamName")?.focus();
}

async function addTeam(event) {
   event.preventDefault();
   const form = model.viewState.teamForm;
   try {
      await postTeam(form.name);
      form.name = "";
      form.errorMessage = "";
   } catch (error) {
      form.errorMessage = error.message;
   }
   await refreshTournament();
   document.getElementById("teamName")?.focus();
}

function selectTeam(index) {
   const form = model.viewState.matchForm;
   const { name } = model.data.teams[index];
   if (form.selectedTeams.includes(name)) {
      form.selectedTeams = form.selectedTeams.filter((selected) => selected !== name);
   } else {
      form.selectedTeams = [...form.selectedTeams.slice(-1), name];
   }
   model.viewState.teamForm.errorMessage = "";
   form.errorMessage = "";
   setView();
   document.getElementById(`team${index}`).focus();
}

async function addMatch() {
   const form = model.viewState.matchForm;
   const [home, away] = form.selectedTeams;
   try {
      await postMatch(home, away);
      form.selectedTeams = [];
      form.errorMessage = "";
   } catch (error) {
      form.errorMessage = error.message;
   }
   await refreshTournament();
}

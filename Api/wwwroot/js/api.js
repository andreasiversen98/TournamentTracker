async function callApi(path, options = {}) {
   let response;
   try {
      response = await fetch(path, { cache: "no-store", ...options });
   } catch {
      throw new Error("Får ikke kontakt med API-et. Start det, og last siden på nytt.");
   }
   if (!response.ok) throw new Error(await getErrorMessage(response));
   if (response.status === 204) return null;
   return await response.json();
}

async function getErrorMessage(response) {
   try {
      const message = await response.json();
      if (typeof message === "string") return message;
   } catch {}
   return `Noe gikk galt (feil ${response.status}).`;
}

function apiPost(path, data) {
   return callApi(path, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(data),
   });
}

function deleteTournament() {
   return callApi("/tournament", { method: "DELETE" });
}

function getTeams() {
   return callApi("/teams");
}

function getMatches() {
   return callApi("/matches");
}

function getTable() {
   return callApi("/table");
}

function postTeam(name) {
   return apiPost("/teams", { name });
}

function postMatch(home, away) {
   return apiPost("/matches", { home, away });
}

function postResult(number, homeGoals, awayGoals, pictureSeed) {
   return apiPost(`/matches/${number}/result`, { homeGoals, awayGoals, pictureSeed });
}

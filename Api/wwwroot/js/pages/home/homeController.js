function getNextMatch() {
   return model.data.matches.find((match) => !match.isPlayed);
}

function countPlayedMatches() {
   return model.data.matches.filter((match) => match.isPlayed).length;
}

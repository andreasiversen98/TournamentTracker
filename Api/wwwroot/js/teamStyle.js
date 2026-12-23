const teamStyles = [
   { color: "#ff5c49", shape: "triangle" },
   { color: "#1fdca4", shape: "square" },
   { color: "#5f7dff", shape: "diamond" },
   { color: "#ffc12b", shape: "circle" },
];

const shapePoints = {
   triangle: [[0, -1.15], [1, 0.7], [-1, 0.7]],
   square: [[-0.85, -0.85], [0.85, -0.85], [0.85, 0.85], [-0.85, 0.85]],
   diamond: [[0, -1.15], [1.15, 0], [0, 1.15], [-1.15, 0]],
};

function getTeamStyle(teamName) {
   const index = model.data.teams.findIndex((team) => team.name === teamName);
   return teamStyles[index % teamStyles.length];
}

function getTeamIcon(teamName) {
   const style = getTeamStyle(teamName);
   return /*html*/ `
      <svg class="team-icon" viewBox="-1.3 -1.3 2.6 2.6" aria-hidden="true">
         <g fill="none" stroke="${style.color}" stroke-width="0.2">${getScaledShape(style.shape, 1)}</g>
         <g fill="${style.color}">${getScaledShape(style.shape, 0.45)}</g>
      </svg>
   `;
}

function getTeamLogo(teamName) {
   const style = getTeamStyle(teamName);
   const rings = [1, 0.8, 0.6, 0.4, 0.2].map((size) => getScaledShape(style.shape, size)).join("");
   return /*html*/ `<svg class="team-logo" viewBox="-1.2 -1.2 2.4 2.4" stroke="${style.color}" aria-hidden="true">${rings}</svg>`;
}

function getScaledShape(shape, size) {
   const points = shapePoints[shape];
   if (!points) return `<circle r="${size * 0.95}" />`;
   const corners = points.map(([x, y]) => `${x * size},${y * size}`).join(" ");
   return `<polygon points="${corners}" />`;
}

function traceShape(context, shape, x, y, size) {
   context.beginPath();
   const points = shapePoints[shape];
   if (!points) {
      context.arc(x, y, size * 0.95, 0, Math.PI * 2);
      return;
   }
   for (const [pointX, pointY] of points) {
      context.lineTo(x + pointX * size, y + pointY * size);
   }
   context.closePath();
}

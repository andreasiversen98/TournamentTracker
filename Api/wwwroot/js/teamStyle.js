const teamColors = [
   "#ff5c49", "#1fdca4", "#5f7dff", "#ffc12b", "#c56bff", "#ff8a33",
   "#3fd0ff", "#ff6fb0", "#b8e84a", "#e4defa", "#c98f66", "#7f9bb5",
];
const teamShapes = [
   "triangle", "square", "diamond", "circle", "hexagon", "star",
   "cross", "hourglass", "arrow", "arch", "sun", "parallelogram",
];

const shapePoints = {
   triangle: [[0, -1.15], [1, 0.7], [-1, 0.7]],
   square: [[-0.85, -0.85], [0.85, -0.85], [0.85, 0.85], [-0.85, 0.85]],
   diamond: [[0, -1.15], [1.15, 0], [0, 1.15], [-1.15, 0]],
   hexagon: [[0, -1.05], [0.91, -0.525], [0.91, 0.525], [0, 1.05], [-0.91, 0.525], [-0.91, -0.525]],
   star: [[0, -1.18], [0.32, -0.32], [1.18, 0], [0.32, 0.32], [0, 1.18], [-0.32, 0.32], [-1.18, 0], [-0.32, -0.32]],
   cross: [
      [-0.38, -1], [0.38, -1], [0.38, -0.38], [1, -0.38], [1, 0.38], [0.38, 0.38],
      [0.38, 1], [-0.38, 1], [-0.38, 0.38], [-1, 0.38], [-1, -0.38], [-0.38, -0.38],
   ],
   hourglass: [[-0.9, -1], [0.9, -1], [0.3, 0], [0.9, 1], [-0.9, 1], [-0.3, 0]],
   arrow: [[0, -1.1], [1, 0], [1, 0.95], [0, 0.3], [-1, 0.95], [-1, 0]],
   arch: [
      [-0.85, 1], [-0.85, -0.15], [-0.82, -0.37], [-0.74, -0.58], [-0.6, -0.75],
      [-0.43, -0.89], [-0.22, -0.97], [0, -1], [0.22, -0.97], [0.42, -0.89],
      [0.6, -0.75], [0.74, -0.57], [0.82, -0.37], [0.85, -0.15], [0.85, 1],
   ],
   sun: [
      [0, -1.15], [0.28, -0.67], [0.81, -0.81], [0.67, -0.28],
      [1.15, 0], [0.67, 0.28], [0.81, 0.81], [0.28, 0.67],
      [0, 1.15], [-0.28, 0.67], [-0.81, 0.81], [-0.67, 0.28],
      [-1.15, 0], [-0.67, -0.28], [-0.81, -0.81], [-0.28, -0.67],
   ],
   parallelogram: [[-0.5, -0.8], [1.15, -0.8], [0.5, 0.8], [-1.15, 0.8]],
};

function getTeamStyle(teamName) {
   return getStyleByIndex(model.data.teams.findIndex((team) => team.name === teamName));
}

function getStyleByIndex(index) {
   const round = Math.floor(index / teamColors.length);
   return {
      shape: teamShapes[(index + round) % teamShapes.length],
      color: teamColors[index % teamColors.length],
   };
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
   return createLogo(getTeamStyle(teamName), [1, 0.8, 0.6, 0.4, 0.2]);
}

function getNextTeamLogo() {
   return createLogo(getStyleByIndex(model.data.teams.length), [1]);
}

function createLogo(style, sizes) {
   const rings = sizes.map((size) => getScaledShape(style.shape, size)).join("");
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

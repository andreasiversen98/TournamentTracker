let model = {
   app: {
      currentPage: "home",
      errorMessage: "",
   },

   viewState: {
      arena: {
         matchNumber: 1,
         isPlaying: false,
         message: "",
      },

      teamForm: {
         name: "",
         errorMessage: "",
      },

      matchForm: {
         selectedTeams: [],
         errorMessage: "",
      },
   },

   data: {
      teams: [],
      matches: [],
      table: [],
      pictures: {},
   },
};

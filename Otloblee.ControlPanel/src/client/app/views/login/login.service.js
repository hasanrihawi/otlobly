(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('loginService', loginService);

    loginService.$inject = ['$http', '$location', 'common', 'exception'];
    /* @ngInject */
    function loginService($http, $location, common, exception) {
        var logger = common.logger;
      
        var service = {
            register: registerNewUser
          
        };

        return service;

        function registerNewUser(user)
        {
            return $http.post('api/account/Add', {
                    Email:     user.email,
                    Username: user.userName,
                    FirstName: user.firstName,
                    LastName:  user.lastName,
                    Password: user.password,
                    ConfirmPassword: user.confirmPassword
            })
               .then(registerComplete)
               .catch(function (message) {
                   exception.catcher('XHR Failed for registering New User')(message);
               });

            function registerComplete(data, status, headers, config) {
                return data.data;
            }
        }

     

    }
})();



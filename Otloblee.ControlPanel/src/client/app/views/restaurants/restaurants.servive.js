(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('restaurantsService', restaurantsService);

    restaurantsService.$inject = ['$http', '$location', 'common', 'exception'];
    /* @ngInject */
    function restaurantsService($http, $location, common, exception) {

        var logger = common.logger;
        var localRestaurantInfo = null;
        var selectedResturantId;
        var service = {
            getAll: getAllRestaurants,
            changeActivation: changeRestaurantActivation,
            deleteRestaurant: deleteRestaurant,
            resturantInfo: {
                getById: getRestaurantInfo,
                setRestaurantInfo: setRestaurantInfo,
                getSelectedResturant: getSelectedResturant,
                uploadLogo: uploadLogo,
                setMapLocation: setMapLocation,
                getMapLocation: getMapLocation
            },
            Menus: {
                get: getMenus,
                getById: getMenuInfo,
                getCategorise: getMenusCategorise,  
                Add: AddMenus,
                edit: editMenus,
                deleteMenu: deleteMenu,
                meals: {
                    get: getMeals,
                    getById: getMealInfo,
                    add: addMeals,
                    edit: editMeals,
                    deleteMeal:deleteMeal
                }
            },
            Photos: {
                get: getPhotos,
                add: addPhotos,
                edit:editPhotos
            },
            users: {
                get: getUsers,
                add: addUser,
                remove: removeUser
            }
        };

        return service;

        function getLang() {
            return 'Ar';
        }

        function getAllRestaurants() {
            return $http.get('api/Restaurant/Search')
         .then(getAllRestaurantsComplete)
         .catch(function (message) {
             exception.catcher('XHR Failed for Getting Restaurants')(message);
         });

            function getAllRestaurantsComplete(data, status, headers, config) {
                console.log(data);
                return data.data.result;
            }
           // return [
           //   {
           //       "id": 'fb34546e-de7a-4d78-8912-6b2963c80833',
           //       "name": "مطعم الدانا",
           //       "email": "safwat.exe@hotmail.com",
           //       "createdByUser": "Safwat Ghannoum",
           //       "createdByUserId": "fb34546e-de7a-4d78-8912-6b2963c80333",
           //       "country": "Syria",
           //       "isAvailable": false,
           //       "isSuspended": true,
           //       "feesPaymentType": "Monthly",
           //   },
          
           // ];

        }

        function getSelectedResturant() {
            console.log('---------');

            console.log(localRestaurantInfo);

            if (localRestaurantInfo) {
                return common.$q.when(localRestaurantInfo);
            }
            return common.$q.when(null);
        }

        function getRestaurantInfo(restaurantId) {
            if (localRestaurantInfo && localRestaurantInfo.id == restaurantId) {
                return common.$q.when(localRestaurantInfo);
            }
            selectedResturantId = restaurantId;
            return $http.get('api/Restaurant/Get?id=' + restaurantId + '&Lng=' + getLang())
                .then(getAllRestaurantsComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for Getting Restaurants')(message);
                });

            function getAllRestaurantsComplete(data, status, headers, config) {
                console.log('****');
                console.log(data);
                localRestaurantInfo = data.data.result;
                return localRestaurantInfo;
            }
            //return {
            //    id: 'fb34546e-de7a-4d78-8912-6b2963c80833',
            //    name: 'AL Dana',
            //    arabicName: 'الدانا',
            //    country: 'Turkey',
            //    restaurantType: 'Syrian',
            //    foodType: 'Fast Food',
            //    fullAddress: 'Turkey- Mersin - Mazitli 435mah No:44',
            //    startWorkTime: '08:00',
            //    endWorkTime: '05:00',
            //    minFreeDelivery: '20',
            //    deliveryFee: '10',
            //    currency: 'TRY',
            //    logo: '',
            //    referenceCode: '4534trettey3566',
            //    createdDateTime: '16/01/2016',
            //    phoneNumber1: '(382)-122-5003',
            //    phoneNumber2: '(382)-122-5443',
            //    website: 'www.aldana.com',
            //    email: 's.ghannoum@hotmail.com',
            //    description: 'some texts',
            //    fees: '440',
            //    feesPaymentType: 'Monthly',
            //    gPSLng: '10.55446',
            //    gPSLat: '11.444444',
            //    isAvailable: true,
            //    isSuspended: false,
            //}
        }
        
        function changeRestaurantActivation(restaurantId, state) {
           
        }

        function deleteRestaurant(restaurantId) {
         
        }

    
        function setRestaurantInfo(restaurant) {
            return $http.post('api/Restaurant/update', restaurant)
            .then(getAllRestaurantsComplete)
            .catch(function (message) {
                exception.catcher('XHR Failed for Getting Restaurants')(message);
            });

            function getAllRestaurantsComplete(data, status, headers, config) {
                console.log('****');
                console.log(data);
                localRestaurantInfo = data.data.result;
                return localRestaurantInfo;
            }
        }
        function uploadLogo(restaurantId,logo) {

        }
        function setMapLocation(restaurantId,location) {

        }
        function getMapLocation(restaurantId,location) {

        }
        function getMenus(restaurantId) {

        }
        function getMenuInfo(menuId) {

        }
        function getMenusCategorise() {
            
        }
        function AddMenus(restaurantId,menu) {

        }
        function editMenus(restaurantId,menu) {

        }
        function deleteMenu(restaurantId,menuId) {

        }
        function getMeals(restaurantId,menuId) {

        }
        function getMealInfo(mealId) {

        }
        function addMeals(menuId) {

        }

        function editMeals(mealId) {

        }
        function deleteMeal(mealId) {

        }
        function getPhotos(restaurantId) {

        }
        function addPhotos(restaurantId) {

        }
        function editPhotos(photoId) {

        }

        function getUsers(restaurantId) {

        }

        function removeUser(userId) {

        }

        function addUser(restaurantId,email) {

        }
       
    }
})();



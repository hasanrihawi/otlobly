(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('restaurantsService', restaurantsService);

    restaurantsService.$inject = ['$http', '$location', 'common', 'exception'];
    /* @ngInject */
    function restaurantsService($http, $location, common, exception) {

        var logger = common.logger;
        var localRestaurantInfo;
        var service = {
            getAll: getAllRestaurants,
            changeActivation: changeRestaurantActivation,
            deleteRestaurant: deleteRestaurant,
            resturantInfo: {
                getById: getRestaurantInfo,
                setRestaurantInfo: setRestaurantInfo,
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


        function getAllRestaurants() {
            return [
              {
                  "id": 'fb34546e-de7a-4d78-8912-6b2963c80833',
                  "name": "مطعم الدانا",
                  "email": "safwat.exe@hotmail.com",
                  "createdByUser": "Safwat Ghannoum",
                  "createdByUserId": "fb34546e-de7a-4d78-8912-6b2963c80333",
                  "country": "Syria",
                  "isAvailable": false,
                  "isSuspended": true,
                  "feesPaymentType": "Monthly",
              },
              {
                  "id": 'fb34546e-de7a-4d78-8912-6b2963c80822',
                  "name": "الشرق",
                  "email": "safwat.exe@hotmail.com",
                  "createdByUser": "Hasan",
                  "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                  "country": "Syria",
                  "isAvailable": true,
                  "isSuspended": true,
                  "feesPaymentType": "Monthly",
              },
             {
                 "id": 'fb34546e-de7a-4d78-8912-6b2963c80811',
                 "name": "شاورما",
                 "email": "safwat.exe@hotmail.com",
                 "createdByUser": "Safwat ghannoum",
                 "createdByUserId": "fb34546e-de7a-4d78-8912-6b2963c80333",
                 "country": "Syria",
                 "isAvailable": true,
                 "isSuspended": true,
                 "feesPaymentType": "Monthly",
             },
           {
               "id": 'fb34546e-de7a-4d78-8912-6b2963c808yt',
               "name": "دومينوز",
               "email": "safwat.exe@hotmail.com",
               "createdByUser": "(382)-122-5003",
               "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
               "country": "Syria",
               "isAvailable": false,
               "isSuspended": true,
               "feesPaymentType": "Monthly",
           },
             {
                 "id": 'fb34546e-de7a-4d78-8912-6b2963c808y1',
                 "name": "دومينوز",
                 "email": "safwat.exe@hotmail.com",
                 "createdByUser": "(382)-122-5003",
                 "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                 "country": "Syria",
                 "isAvailable": true,
                 "isSuspended": true,
                 "feesPaymentType": "Monthly",
             },
               {
                   "id": 'fb34546e-de7a-4d78-8912-6b2963c808y2',
                   "name": "دومينوز",
                   "email": "safwat.exe@hotmail.com",
                   "createdByUser": "(382)-122-5003",
                   "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                   "country": "Syria",
                   "isAvailable": true,
                   "isSuspended": false,
                   "feesPaymentType": "Monthly",
               },
                 {
                     "id": 'fb34546e-de7a-4d78-8912-6b2963c808y3',
                     "name": "دومينوز",
                     "email": "safwat.exe@hotmail.com",
                     "createdByUser": "(382)-122-5003",
                     "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                     "country": "Syria",
                     "isAvailable": false,
                     "isSuspended": true,
                     "feesPaymentType": "Monthly",
                 },
                   {
                       "id": 'fb34546e-de7a-4d78-8912-6b2963c808y4',
                       "name": "دومينوز",
                       "email": "safwat.exe@hotmail.com",
                       "createdByUser": "(382)-122-5003",
                       "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                       "country": "Syria",
                       "isAvailable": false,
                       "isSuspended": false,
                       "feesPaymentType": "Monthly",
                   },
                     {
                         "id": 'fb34546e-de7a-4d78-8912-6b2963c808y5',
                         "name": "دومينوز",
                         "email": "safwat.exe@hotmail.com",
                         "createdByUser": "(382)-122-5003",
                         "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                         "country": "Syria",
                         "isAvailable": true,
                         "isSuspended": true,
                         "feesPaymentType": "Monthly",
                     },
                       {
                           "id": 'fb34546e-de7a-4d78-8912-6b2963c808y6',
                           "name": "دومينوز",
                           "email": "safwat.exe@hotmail.com",
                           "createdByUser": "(382)-122-5003",
                           "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                           "country": "Syria",
                           "isAvailable": true,
                           "isSuspended": true,
                           "feesPaymentType": "Monthly",
                       },
                         {
                             "id": 'fb34546e-de7a-4d78-8912-6b2963c808y7',
                             "name": "دومينوز",
                             "email": "safwat.exe@hotmail.com",
                             "createdByUser": "(382)-122-5003",
                             "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                             "country": "Syria",
                             "isAvailable": false,
                             "isSuspended": false,
                             "feesPaymentType": "Monthly",
                         },
                           {
                               "id": 'fb34546e-de7a-4d78-8912-6b2963c808y8',
                               "name": "دومينوز",
                               "email": "safwat.exe@hotmail.com",
                               "createdByUser": "(382)-122-5003",
                               "createdByUserId": "fb34546e-de7a-4d78-8912-633963c80333",
                               "country": "Syria",
                               "isAvailable": false,
                               "isSuspended": true,
                               "feesPaymentType": "Monthly",
                           },
            ];

        }

        function getRestaurantInfo(restaurantId) {
            return {
                id: 'fb34546e-de7a-4d78-8912-6b2963c80833',
                name: 'AL Dana',
                arabicName: 'الدانا',
                country: 'Turkey',
                restaurantType: 'Syrian',
                foodType: 'Fast Food',
                fullAddress: 'Turkey- Mersin - Mazitli 435mah No:44',
                startWorkTime: '08:00',
                endWorkTime: '05:00',
                minFreeDelivery: '20',
                deliveryFee: '10',
                currency: 'TRY',
                logo: '',
                referenceCode: '4534trettey3566',
                createdDateTime: '16/01/2016',
                phoneNumber1: '(382)-122-5003',
                phoneNumber2: '(382)-122-5443',
                website: 'www.aldana.com',
                email: 's.ghannoum@hotmail.com',
                description: 'some texts',
                fees: '440',
                feesPaymentType: 'Monthly',
                gPSLng: '10.55446',
                gPSLat: '11.444444',
                isAvailable: true,
                isSuspended: false,
            }
        }
        
        function changeRestaurantActivation(restaurantId, state) {
           
        }

        function deleteRestaurant(restaurantId) {

        }

    
        function setRestaurantInfo(restaurant) {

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



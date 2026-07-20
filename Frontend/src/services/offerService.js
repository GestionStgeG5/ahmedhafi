import axios from 'axios';

const API_URL = '/api/offers';

export default {
  getOffers() {
    return axios.get(API_URL);
  },
  createOffer(offerData) {
    return axios.post(API_URL, offerData);
  }
};

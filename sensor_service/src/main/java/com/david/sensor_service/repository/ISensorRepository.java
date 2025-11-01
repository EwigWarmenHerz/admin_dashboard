package com.david.sensor_service.repository;

import com.david.sensor_service.models.Sensor;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface ISensorRepository extends MongoRepository<Sensor, String> {

}

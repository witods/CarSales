-- Seed data for CarSales: uses the car images already shipped in wwwroot/images/cars
-- Run once, after 'dotnet ef database update'.
INSERT INTO Cars (Make, Model, Year, Price, Color, Description, ImageUrl) VALUES
('AUDI','Q5',2021,38900.00,'WHITE','Premium compact SUV with quattro all-wheel drive and virtual cockpit.','/images/cars/0865705e-e6af-44ed-9f2f-a51eabf35a06.png'),
('JEEP','WRANGLER',2022,45500.00,'GREEN','Off-road ready four-door Wrangler Sahara with removable roof panels.','/images/cars/204eb5d8-eb4a-4b5e-a56b-f7c4036795c6.png'),
('HYUNDAI','TUCSON',2022,27900.00,'RED','Modern family SUV with lane assist and a large infotainment screen.','/images/cars/42c3433e-22e8-4322-886c-262b55b4840c.png'),
('BMW','330I',2023,46900.00,'GREY','Sporty sedan with M-sport package, leather seats and digital dashboard.','/images/cars/4a1044d0-0ab7-4151-a26c-9bf15265af67.png'),
('CHEVROLET','SILVERADO',2020,41200.00,'BLACK','Crew cab pickup with towing package, ideal for work and leisure.','/images/cars/567764c3-ef28-4f8c-a6da-5a1624c614d6.png'),
('NISSAN','ALTIMA',2023,24500.00,'WHITE','Comfortable mid-size sedan with good fuel economy and driver assist.','/images/cars/5b61c4ac-98b0-490b-a857-3a5bc2f18694.png'),
('TOYOTA','CAMRY',2017,16800.00,'SILVER','Reliable sedan with a well documented service history.','/images/cars/7400c56d-3b54-44dd-be86-8bd4a6eb3dbb.png'),
('FORD','MUSTANG',2019,33900.00,'RED','V8 coupe with performance exhaust and black alloy wheels.','/images/cars/7c253b34-10cc-491c-a32c-07f05d689192.png'),
('HONDA','CIVIC',2018,15900.00,'BLUE','Sporty compact with low mileage, economical and cheap to insure.','/images/cars/9b3d6eef-8a7d-4ca6-a2cc-b74153591918.png'),
('MERCEDES-BENZ','C 300',2022,44900.00,'BLACK','Luxury sedan with AMG line styling and full leather interior.','/images/cars/ae57de65-8fd7-4d08-ab5d-8c2491cbc20e.png'),
('SUBARU','OUTBACK',2017,19500.00,'GREEN','All-wheel drive wagon with roof rails, great for trips and winter.','/images/cars/cd356a67-b7d5-409e-902f-7a22af965c6b.png'),
('KIA','TELLURIDE',2023,43800.00,'BLUE','Spacious seven-seat SUV with panoramic roof and heated seats.','/images/cars/d28680f5-4b2d-444b-b5e6-3249babff897.png'),
('TESLA','MODEL 3',2021,33500.00,'WHITE','Electric sedan with autopilot, long range battery and fast charging.','/images/cars/f0bf8f94-9623-49fc-a7af-4a8eaa94fc79.png');

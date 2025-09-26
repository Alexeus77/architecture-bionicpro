CREATE TABLE IF NOT EXISTS sensor_data_local
(
    user_id UInt64,
    country_code FixedString(2),
    sensor_id UInt64,
    ts DateTime,
    value Float64,
    user_sub UInt64,
    user_sub_type UInt8
)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (user_id, ts)

INSERT INTO sensor_data_local VALUES
(1, 'US', 101, '2023-10-01 10:00:00', 23.5, 23345, 1),
(1, 'US', 102, '2023-10-01 11:00:00', 24.0, 23345, 1),
(2, 'FR', 103, '2023-10-01 10:30:00', 19.5, 67890, 2),
(3, 'DE', 104, '2023-10-01 12:00:00', 21.0, 12345, 1),
(2, 'FR', 105, '2023-10-01 13:00:00', 20.0, 67890, 2);
(3, 'RU', 106, '2023-10-01 14:00:00', 22.5, 12345, 1);

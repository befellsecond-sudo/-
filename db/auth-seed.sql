-- Учебные хэши ASP.NET Identity для трёх учётных записей из seed.sql.
BEGIN;

UPDATE users AS account
SET password_hash = demo.password_hash
FROM (VALUES
    (3, 'receiver.demo', 'Receiver', 'AQAAAAIAAYagAAAAEOWzSdqVgS1msPoW/n3G6uVRk7A0fqzXsurP0dvGWP78ITZ6bEKSR38bZmltLZuUrg=='),
    (5, 'expert.demo', 'Expert', 'AQAAAAIAAYagAAAAELqzZmqcRs5NTRtX2tQ9EOCyuJw/mcD1UppOJe7LzkUZ5hCDc2i4HDAaxsj0zRXrQA=='),
    (6, 'expert.second', 'Expert', 'AQAAAAIAAYagAAAAEMwk4kXpsnUYwJKEZYpFJxSk7MbH7UqNdAJwxQ65hghSlhnONtL9/IsZR9gE230omg==')
) AS demo(id, login, role, password_hash)
WHERE account.id = demo.id
  AND account.login = demo.login
  AND account.role = demo.role
  AND account.password_hash IS NULL;

COMMIT;

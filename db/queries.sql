-- Новые заявки, сначала самые свежие.
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC, id DESC;

-- Заявки с отображаемым названием вида осмотра.
SELECT t.number, t.title, it.name AS inspection_type_name, t.status
FROM tickets AS t
JOIN inspection_types AS it ON it.id = t.inspection_type_id
ORDER BY t.created_at DESC, t.id DESC;

-- Количество заявок в каждом из четырёх статусов на учебных данных.
SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;

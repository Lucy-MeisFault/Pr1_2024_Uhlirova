<!DOCTYPE html>
<html lang="cs">
<head>
    <meta charset="UTF-8">
    <title>3. Převod času</title>
    <style>
        body { font-family: sans-serif; max-width: 500px; margin: 20px auto; }
        .vysledek { background: lightgreen; padding: 10px; }
    </style>
</head>
<body>

<?php
$totalSeconds = 4654651;
$seconds = $totalSeconds %60;
$minutes = intdiv($totalSeconds, 60);
$hours = intdiv($minutes, 60);
$minutes = $minutes %60;
?>

<h1>Převod času</h1>

<p>Zadaný čas: <?php echo $totalSeconds; ?> sekund</p>

<div class="vysledek">
    Výsledek: <?php echo $hours; ?> hodin, <?php echo $minutes; ?> minut a <?php echo $seconds; ?> sekund
</div>

</body>
</html>

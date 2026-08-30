# Repository Contents

This repository contains the Unity project, gaze-mapping data, processed video data, heatmaps, analysis code, and comparison results used in our study.

## Analysis and Plots Python Notebook

The **Analysis and Plots Python Notebook** contains all Python code used to perform the data analysis and generate the plots reported in the study.

This includes code for processing the collected data, computing evaluation metrics, analyzing reconstructed gaze, and generating the figures and visualizations used in the paper.

## attacker_reconstructed_gaze_error

The **attacker_reconstructed_gaze_error** directory contains files from three evaluation runs performed by the attacker to compute the reconstructed gaze error.

## all_participants_gaze_mapped_data

The **all_participants_gaze_mapped_data** directory contains the collider-based gaze-mapping files for all participants.

For each reconstructed gaze sample, the application performs a raycast into the scene and records the object or Area of Interest (AOI) intersected by the reconstructed gaze.

A reconstructed gaze sample can intersect up to two objects in the current experimental setup. However, the CSV format provides space for recording up to four intersected objects.

These files represent the application-side mapping between the reconstructed gaze and the content presented in the scene.

## all_participants_inferred_video_heatmaps

The **all_participants_inferred_video_heatmaps** directory contains the heatmaps generated for each participant from both reconstructed gaze and processed video data.

Heatmaps labeled:

- **A-1 to A-4** correspond to heatmaps generated from the collider-based reconstructed gaze data.
- **GT1 to GT4** correspond to heatmaps generated from the processed video data and are used as proxy ground-truth heatmaps.

Each heatmap corresponds to one of the four product-selection tasks used in the study.

Therefore, for each participant:

- **A-1 / GT1** represent the first product,
- **A-2 / GT2** represent the second product,
- **A-3 / GT3** represent the third product, and
- **A-4 / GT4** represent the fourth product.

The paired reconstructed-gaze and video-derived heatmaps are used to compare the spatial attention patterns obtained using the two methods.

## all_participants_video_processed_final_data

The **all_participants_video_processed_final_data** directory contains the final comparison results obtained from the reconstructed-gaze heatmaps and the corresponding video-derived heatmaps.

These files contain the evaluation results computed for each pair of heatmaps and are used to quantify the similarity between attention patterns reconstructed from the collider-based gaze data and those obtained after processing the recorded videos.

## Grocery

The **Grocery** directory contains the Unity project used for the study.

It includes the Unity assets, scripts, project settings, packages, and scenes required to run the virtual grocery-store application and reproduce the experimental environment.

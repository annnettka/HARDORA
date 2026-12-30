import API from '../api.js'

export async function uploadEditorImages(files: Iterable<File>, normalize: (value: string) => string = value => value,
  onFailure?: () => void) {
  const uploaded: string[] = []
  for (const file of files) {
    try {
      const response = await API.uploadFileToDataUrl(file)
      if (response?.url) uploaded.push(normalize(response.url))
    } catch (error) {
      if (!onFailure) throw error
      onFailure()
    }
  }
  return uploaded
}

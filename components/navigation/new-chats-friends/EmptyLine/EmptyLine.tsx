"use client"

import styles from "./EmptyLine.module.css"

export default function EmptyLine({ children }: { children: string }) {
  return <p className={styles["empty-line"]}>{children}</p>
}

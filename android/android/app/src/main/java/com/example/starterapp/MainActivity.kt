package com.example.starterapp

import android.os.Bundle
import android.view.Gravity
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity

class MainActivity : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        val textView = TextView(this).apply {
            text = "Android APK собран в GitHub Actions!"
            textSize = 18f
            gravity = Gravity.CENTER
        }
        setContentView(textView)
    }
}

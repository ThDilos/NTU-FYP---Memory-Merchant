#! /usr/bin/python3
import os

def main():
    dic = {}

    for root, dirs, files in os.walk(os.path.dirname(os.path.realpath(__file__))):
        for file in files:
            if not root in dic:
                dic[root] = 1
                print("### " + root.removeprefix("E:\\Unity Projects\\NTU FYP - Memory Merchant\\Assets\\Scripts\\"))
            if file.endswith('.cs'):
                filepath = "#### " + file
                print(filepath)

if (__name__ == "__main__"):
    main()